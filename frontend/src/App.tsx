import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom'
import { AuthProvider } from './context/AuthContext'
import Login from './pages/Login'
import Dashboard from './pages/Dashboard'
import Patients from './pages/Patients'
import Appointments from './pages/Appointments'
import ProtectedRoute from './components/ProtectedRoute'
import './App.css'

/**
 * Main App component.
 * 
 * Clean Code Concepts:
 * - Component composition: Uses Router, AuthProvider, and Route components
 * - Separation of concerns: Routing logic separated from business logic
 * - Single responsibility: Handles routing configuration
 * 
 * Folder Structure Philosophy:
 * - Components are organized by feature/domain
 * - Pages represent top-level routes
 * - Context provides global state management
 */
function App() {
  return (
    <AuthProvider>
      <Router>
        <Routes>
          <Route path="/login" element={<Login />} />
          <Route
            path="/dashboard"
            element={
              <ProtectedRoute>
                <Dashboard />
              </ProtectedRoute>
            }
          />
          <Route
            path="/patients"
            element={
              <ProtectedRoute>
                <Patients />
              </ProtectedRoute>
            }
          />
          <Route
            path="/appointments"
            element={
              <ProtectedRoute>
                <Appointments />
              </ProtectedRoute>
            }
          />
          <Route path="/" element={<Navigate to="/dashboard" replace />} />
        </Routes>
      </Router>
    </AuthProvider>
  )
}

export default App

