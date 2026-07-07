import React from 'react'
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom'
import './App.css'

function App() {
  return (
    <Router>
      <div className="min-h-screen bg-gray-900 text-white">
        <nav className="bg-gray-800 p-4">
          <h1 className="text-2xl font-bold">NeuraGraph</h1>
        </nav>
        
        <Routes>
          <Route path="/" element={<Dashboard />} />
          <Route path="/graph" element={<MemoryGraph />} />
          <Route path="/chat" element={<AIChat />} />
          <Route path="/timeline" element={<Timeline />} />
          <Route path="/search" element={<Search />} />
          <Route path="/projects" element={<Projects />} />
        </Routes>
      </div>
    </Router>
  )
}

// Placeholder components
const Dashboard = () => <div className="p-8"><h2>Dashboard</h2></div>
const MemoryGraph = () => <div className="p-8"><h2>Memory Graph</h2></div>
const AIChat = () => <div className="p-8"><h2>AI Chat</h2></div>
const Timeline = () => <div className="p-8"><h2>Timeline</h2></div>
const Search = () => <div className="p-8"><h2>Search</h2></div>
const Projects = () => <div className="p-8"><h2>Projects</h2></div>

export default App
