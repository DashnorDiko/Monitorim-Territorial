import { LoginForm } from "./components/LoginForm";
import { AnomaliteMap } from "./components/AnomaliteMap";
import { useAuth } from "./context/AuthContext";

function App() {
  const { auth } = useAuth();
  if (!auth) {
    return <LoginForm />;
  }

  return <AnomaliteMap />;
}

export default App;
