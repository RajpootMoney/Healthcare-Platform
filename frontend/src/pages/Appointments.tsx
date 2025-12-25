import { useAuth } from '../context/AuthContext'
import '../App.css'

const Appointments: React.FC = () => {
  const { user } = useAuth()

  return (
    <div className="app">
      <div className="container">
        <div className="card">
          <h1 style={{ color: '#333' }}>Appointments</h1>
          <p style={{ color: '#666' }}>Appointment management functionality coming soon...</p>
        </div>
      </div>
    </div>
  )
}

export default Appointments

