import { useState } from 'react';
import { clearToken, getToken } from "./api/client";
import { LandingPage } from './pages/LandingPage';

export function App() {
  const [isLoggedIn, setIsLoggedIn] = useState(() => getToken() !== null)

  if (!isLoggedIn) {
    return <LandingPage onAuthSuccess={() => setIsLoggedIn(true)} />;
  }

  return (
    <main>
      <h1>Logged into Stride!</h1>
      <button
        type="button"
        onClick={() => {
          clearToken();
          setIsLoggedIn(false);
        }}
      >
        Log out
      </button>
    </main>
  );
}

export default App
