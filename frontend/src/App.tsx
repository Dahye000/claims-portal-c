import { HealthStatus } from './features/health/HealthStatus'

function App() {
  return (
    <main className="container">
      <h1>Claims Portal</h1>
      <p>Insurance claim submission, review and approval.</p>
      <HealthStatus />
    </main>
  )
}

export default App
