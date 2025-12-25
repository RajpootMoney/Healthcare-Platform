import React from 'react'
import ReactDOM from 'react-dom/client'
import App from './App.tsx'
import './index.css'

/**
 * Main entry point for the React application.
 * 
 * Clean Code Concepts:
 * - Separation of concerns: Main entry point only handles rendering
 * - Single responsibility: Only responsible for mounting the app
 */
ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <App />
  </React.StrictMode>,
)

