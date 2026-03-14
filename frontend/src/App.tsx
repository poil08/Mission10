import { useEffect, useState } from 'react';

// Main React component for the frontend application.
// This component fetches bowler data from the ASP.NET API
// and renders the heading and table components that display
// the bowling league information.

type Bowler = {
  bowlerFirstName: string;
  bowlerMiddleInit: string | null;
  bowlerLastName: string;
  teamName: string;
  bowlerAddress: string;
  bowlerCity: string;
  bowlerState: string;
  bowlerZip: string;
  bowlerPhoneNumber: string;
};

function Heading() {
  return <h1>Bowling League Bowlers</h1>;
}

function BowlerTable({ bowlers }: { bowlers: Bowler[] }) {
  return (
    <table>
      <thead>
        <tr>
          <th>Name</th>
          <th>Team</th>
          <th>Address</th>
          <th>City</th>
          <th>State</th>
          <th>Zip</th>
          <th>Phone</th>
        </tr>
      </thead>

      <tbody>
        {bowlers.map((b, i) => (
          <tr key={i}>
            <td>
              {b.bowlerFirstName} {b.bowlerMiddleInit ?? ''} {b.bowlerLastName}
            </td>
            <td>{b.teamName}</td>
            <td>{b.bowlerAddress}</td>
            <td>{b.bowlerCity}</td>
            <td>{b.bowlerState}</td>
            <td>{b.bowlerZip}</td>
            <td>{b.bowlerPhoneNumber}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}

function App() {
  const [bowlers, setBowlers] = useState<Bowler[]>([]);

  useEffect(() => {
    fetch('http://localhost:5178/Bowling/Bowlers')
      .then((res) => res.json())
      .then((data) => setBowlers(data));
  }, []);

  return (
    <>
      <Heading />
      <br />
      <BowlerTable bowlers={bowlers} />
    </>
  );
}

export default App;
