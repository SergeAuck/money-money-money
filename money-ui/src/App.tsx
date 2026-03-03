import { useState } from "react";
import reactLogo from "./assets/react.svg";
import viteLogo from "/vite.svg";
import "./App.css";

type LoanResponse = {
  weeklyPayment: number;
  paybackAmount: number;
  numberOfRepayments: number;
  aprPercentUsed: number;
};

function App() {
  const [amount, setAmount] = useState<number>(100000);
  const [termYears, setTermYears] = useState<number>(2);

  const [result, setResult] = useState<LoanResponse | null>(null);
  const [error, setError] = useState<string | null>(null);

  async function calculateLoan() {
    try {
      const response = await fetch("http://localhost:5106/api/Loan/calculate", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({ amount, termYears }),
      });

      if (!response.ok) {
        const text = await response.text();
        throw new Error(text || "Failed to calculate loan");
      }

      const data: LoanResponse = await response.json();
      setResult(data);
      setError(null);
    } catch (err) {
      setError("Error calculating loan");
      setResult(null);
    }
  }

  return (
    <>
      <div
        style={{
          maxWidth: "400px",
          margin: "40px auto",
          padding: "20px",
          fontFamily: "system-ui",
        }}
      >
        <h1>Loan Calculator</h1>
        <div>
          <label>
            Loan Amount:
            <input
              type="number"
              value={amount}
              onChange={(e) => setAmount(Number(e.target.value))}
            />
          </label>
        </div>
        <div>
          <label>
            Number of Years:
            <input
              type="number"
              value={termYears}
              onChange={(e) => setTermYears(Number(e.target.value))}
            />
          </label>
        </div>
        <button onClick={calculateLoan}>Calculate Loan</button>
        {error && <p style={{ color: "red" }}>{error}</p>}
        {result && (
          <div
            style={{
              marginTop: 20,
              padding: 16,
              border: "1px solid #ddd",
              borderRadius: 8,
            }}
          >
            <h2>Results</h2>
            <p>
              <b>Weekly repayments:</b> ${result.weeklyPayment.toFixed(2)}
            </p>
            <p>
              <b>Payback amount:</b> ${result.paybackAmount.toFixed(2)}
            </p>
            <p>
              <b>Number of repayments:</b> {result.numberOfRepayments}
            </p>
            <p style={{ opacity: 0.7 }}>
              <b>APR used:</b> {result.aprPercentUsed}%
            </p>
          </div>
        )}
      </div>
    </>
  );
}

export default App;
