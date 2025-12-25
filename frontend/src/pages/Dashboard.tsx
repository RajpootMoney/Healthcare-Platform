import { useAuth } from '../context/AuthContext'
import '../App.css'

/**
 * Dashboard page component.
 * 
 * Role-based UI visibility:
 * - Different content shown based on user role
 * - Uses useAuth hook to get current user
 * - Conditional rendering based on role
 */
const Dashboard: React.FC = () => {
  const { user } = useAuth()

  return (
    <div className="app">
      <div className="container">
        <div className="card">
          <h1 style={{ color: '#333', marginBottom: '16px' }}>Dashboard</h1>
          <p style={{ color: '#666' }}>Welcome, {user?.fullName}!</p>
          <p style={{ color: '#666' }}>Role: {user?.role}</p>
          
          <div style={{ marginTop: '24px' }}>
            <h2 style={{ color: '#333', marginBottom: '16px' }}>Quick Actions</h2>
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: '16px' }}>
              {(user?.role === 'Admin' || user?.role === 'Doctor' || user?.role === 'Nurse') && (
                <a href="/patients" style={{ textDecoration: 'none' }}>
                  <div className="card" style={{ cursor: 'pointer', textAlign: 'center' }}>
                    <h3 style={{ color: '#667eea' }}>Patients</h3>
                  </div>
                </a>
              )}
              <a href="/appointments" style={{ textDecoration: 'none' }}>
                <div className="card" style={{ cursor: 'pointer', textAlign: 'center' }}>
                  <h3 style={{ color: '#667eea' }}>Appointments</h3>
                </div>
              </a>
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}

export default Dashboard

