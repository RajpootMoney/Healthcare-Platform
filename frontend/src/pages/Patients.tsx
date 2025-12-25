import { useState, useEffect } from 'react'
import { useAuth } from '../context/AuthContext'
import api from '../services/authService'
import '../App.css'

/**
 * Patients page component.
 * 
 * Clean Code Concepts:
 * - Custom hooks for data fetching (could be extracted)
 * - Component state management
 * - Error handling
 */
const Patients: React.FC = () => {
  const { user } = useAuth()
  const [patients, setPatients] = useState<any[]>([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    // In a real app, this would fetch from an API endpoint
    setLoading(false)
  }, [])

  return (
    <div className="app">
      <div className="container">
        <div className="card">
          <h1 style={{ color: '#333' }}>Patients</h1>
          {loading ? (
            <p>Loading...</p>
          ) : (
            <p style={{ color: '#666' }}>Patient management functionality coming soon...</p>
          )}
        </div>
      </div>
    </div>
  )
}

export default Patients

