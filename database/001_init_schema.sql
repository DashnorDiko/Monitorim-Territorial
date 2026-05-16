SET NOCOUNT ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'mt')
BEGIN
    EXEC('CREATE SCHEMA mt');
END
GO

IF OBJECT_ID('mt.audit_log', 'U') IS NOT NULL DROP TABLE mt.audit_log;
IF OBJECT_ID('mt.anomali_ilegale', 'U') IS NOT NULL DROP TABLE mt.anomali_ilegale;
IF OBJECT_ID('mt.users', 'U') IS NOT NULL DROP TABLE mt.users;
IF OBJECT_ID('mt.roles', 'U') IS NOT NULL DROP TABLE mt.roles;
IF OBJECT_ID('mt.bashki', 'U') IS NOT NULL DROP TABLE mt.bashki;
GO

CREATE TABLE mt.bashki (
    id INT IDENTITY(1,1) PRIMARY KEY,
    emri NVARCHAR(100) NOT NULL UNIQUE,
    kodi NVARCHAR(32) NULL,
    kufiri GEOMETRY NOT NULL,
    created_at DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_bashki_kufiri_srid CHECK (kufiri.STSrid = 6870)
);
GO

CREATE TABLE mt.roles (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE mt.users (
    id INT IDENTITY(1,1) PRIMARY KEY,
    username NVARCHAR(100) NOT NULL UNIQUE,
    password_hash NVARCHAR(255) NOT NULL,
    role_id INT NOT NULL,
    is_active BIT NOT NULL DEFAULT 1,
    created_at DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_users_role FOREIGN KEY (role_id) REFERENCES mt.roles(id)
);
GO

CREATE TABLE mt.anomali_ilegale (
    id INT IDENTITY(1,1) PRIMARY KEY,
    bashki_id INT NOT NULL,
    titull NVARCHAR(200) NOT NULL,
    pershkrim NVARCHAR(1000) NULL,
    status NVARCHAR(30) NOT NULL DEFAULT 'E_RE',
    shkalla_rrezikut TINYINT NOT NULL DEFAULT 2,
    geometry_6870 GEOMETRY NOT NULL,
    imagery_url NVARCHAR(500) NULL,
    created_by_user_id INT NULL,
    created_at DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    updated_at DATETIME2 NULL,
    CONSTRAINT FK_anomali_bashki FOREIGN KEY (bashki_id) REFERENCES mt.bashki(id),
    CONSTRAINT FK_anomali_user FOREIGN KEY (created_by_user_id) REFERENCES mt.users(id),
    CONSTRAINT CK_anomali_geom_srid CHECK (geometry_6870.STSrid = 6870),
    CONSTRAINT CK_anomali_status CHECK (status IN ('E_RE', 'NE_SHQYRTIM', 'KONFIRMUAR', 'REFUZUAR')),
    CONSTRAINT CK_anomali_rrezik CHECK (shkalla_rrezikut BETWEEN 1 AND 5)
);
GO

CREATE TABLE mt.audit_log (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    user_id INT NULL,
    action NVARCHAR(200) NOT NULL,
    target_table NVARCHAR(128) NULL,
    target_id NVARCHAR(128) NULL,
    metadata NVARCHAR(MAX) NULL,
    created_at DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_audit_user FOREIGN KEY (user_id) REFERENCES mt.users(id)
);
GO

CREATE INDEX IX_users_role_id ON mt.users(role_id);
CREATE INDEX IX_anomali_bashki_status ON mt.anomali_ilegale(bashki_id, status);
CREATE INDEX IX_anomali_created_at ON mt.anomali_ilegale(created_at DESC);
GO

CREATE SPATIAL INDEX SIX_bashki_kufiri
ON mt.bashki(kufiri)
USING GEOMETRY_AUTO_GRID;
GO

CREATE SPATIAL INDEX SIX_anomali_geometry
ON mt.anomali_ilegale(geometry_6870)
USING GEOMETRY_AUTO_GRID;
GO

INSERT INTO mt.roles (name)
VALUES ('Admin'), ('Analist'), ('Inspektor');
GO

INSERT INTO mt.users (username, password_hash, role_id)
SELECT 'admin', 'CHANGE_ME_HASH', id FROM mt.roles WHERE name = 'Admin'
UNION ALL
SELECT 'analist.demo', 'CHANGE_ME_HASH', id FROM mt.roles WHERE name = 'Analist'
UNION ALL
SELECT 'inspektor.demo', 'CHANGE_ME_HASH', id FROM mt.roles WHERE name = 'Inspektor';
GO

INSERT INTO mt.bashki (emri, kodi, kufiri)
VALUES
(
    N'Kamëz',
    N'KAM',
    geometry::STGeomFromText('POLYGON((19.73 41.36, 19.87 41.36, 19.87 41.42, 19.73 41.42, 19.73 41.36))', 6870)
),
(
    N'Fushë-Krujë',
    N'FSK',
    geometry::STGeomFromText('POLYGON((19.66 41.45, 19.80 41.45, 19.80 41.52, 19.66 41.52, 19.66 41.45))', 6870)
);
GO

INSERT INTO mt.anomali_ilegale (bashki_id, titull, pershkrim, status, shkalla_rrezikut, geometry_6870, imagery_url, created_by_user_id)
SELECT b.id,
       N'Ndërtim pa leje pranë rrugës kryesore',
       N'Objekt i ri pa dokumentacion në zonë urbane.',
       'KONFIRMUAR',
       4,
       geometry::STGeomFromText('POLYGON((19.79 41.39, 19.81 41.39, 19.81 41.41, 19.79 41.41, 19.79 41.39))', 6870),
       N'/uploads/imagery/kamez-anomali-01.tif',
       u.id
FROM mt.bashki b
CROSS JOIN mt.users u
WHERE b.emri = N'Kamëz' AND u.username = N'analist.demo';
GO

INSERT INTO mt.anomali_ilegale (bashki_id, titull, pershkrim, status, shkalla_rrezikut, geometry_6870, imagery_url, created_by_user_id)
SELECT b.id,
       N'Pikë e dyshimtë ndërtimi në periferi',
       N'Anomali e raportuar nga droni, kërkohet verifikim në terren.',
       'NE_SHQYRTIM',
       3,
       geometry::STGeomFromText('POINT(19.74 41.49)', 6870),
       N'/uploads/imagery/fushe-kruje-anomali-01.tif',
       u.id
FROM mt.bashki b
CROSS JOIN mt.users u
WHERE b.emri = N'Fushë-Krujë' AND u.username = N'inspektor.demo';
GO

CREATE OR ALTER VIEW mt.vw_anomali_geojson_prep
AS
SELECT
    a.id,
    a.bashki_id,
    b.emri AS bashkia,
    a.titull,
    a.pershkrim,
    a.status,
    a.shkalla_rrezikut,
    a.imagery_url,
    a.created_at,
    a.geometry_6870.STGeometryType() AS geometry_type,
    a.geometry_6870.STAsText() AS wkt_6870
FROM mt.anomali_ilegale a
INNER JOIN mt.bashki b ON b.id = a.bashki_id;
GO

CREATE OR ALTER PROCEDURE mt.sp_get_anomalite
    @bashki_id INT = NULL,
    @status NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        id,
        bashki_id,
        bashkia,
        titull,
        pershkrim,
        status,
        shkalla_rrezikut,
        imagery_url,
        created_at,
        geometry_type,
        wkt_6870
    FROM mt.vw_anomali_geojson_prep
    WHERE (@bashki_id IS NULL OR bashki_id = @bashki_id)
      AND (@status IS NULL OR status = @status)
    ORDER BY created_at DESC;
END
GO
