import React from 'react'
import ReactDOM from 'react-dom/client'
import { HashRouter } from 'react-router-dom'
import App from './App'
import { AlertProvider } from './alerts'
import './index.css'

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <HashRouter>
      <AlertProvider>
        <App />
      </AlertProvider>
    </HashRouter>
  </React.StrictMode>,
)
