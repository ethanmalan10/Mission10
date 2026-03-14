import { useState, useEffect } from 'react';
import Header from './components/Header';
import BowlerTable from './components/BowlerTable';

function App() {
  const [bowlers, setBowlers] = useState([]);

  useEffect(() => {
    fetch('http://localhost:5000/api/bowlers')
      .then(res => res.json())
      .then(data => setBowlers(data));
  }, []);

  return (
    <div>
      <Header />
      <BowlerTable bowlers={bowlers} />
    </div>
  );
}

export default App;
