import React, { useEffect, useState } from 'react';

function App() {
  const [health, setHealth] = useState(null);

useEffect(() => {
  fetch('http://localhost:5062/health') // <-- update port if different
    .then(res => res.json())
    .then(data => setHealth(data))
    .catch(err => console.error(err));
}, []);

  return (
    <div style={{ padding: "20px", fontFamily: "Arial" }}>
      <h1>YouTube Shorts Auto-Generator</h1>
      {health 
        ? <p>{health.status} at {new Date(health.timestamp).toLocaleString()}</p>
        : <p>Checking API health...</p>}
    </div>
  );
}

export default App;
