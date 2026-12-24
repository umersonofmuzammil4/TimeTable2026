import { Routes, Route } from 'react-router-dom'
import Home from './pages/Home'
import MainMenu from './pages/MainMenu'
import MyTablePage from './pages/MyTablePage'
import TargetsPage from './pages/TargetsPage'
import ChildrenPage from './pages/ChildrenPage'
import StudentsPage from './pages/StudentsPage'
import TeacherClassPage from './pages/TeacherClassPage'
import PrincipalPage from './pages/PrincipalPage'
import OwnerPage from './pages/OwnerPage'
import PrayPage from './pages/PrayPage'
import ShopPage from './pages/ShopPage'
import CustomersPage from './pages/CustomersPage'
import PartnersPage from './pages/PartnersPage'
import BusinessPage from './pages/BusinessPage'
import RelativesPage from './pages/RelativesPage'
import TravelPage from './pages/TravelPage'
import TravelNotesPage from './pages/TravelNotesPage'
import PlanningForLifePage from './pages/PlanningForLifePage'
import HelpPage from './pages/HelpPage'
import AboutPage from './pages/AboutPage'

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<Home />} />
      <Route path="/menu" element={<MainMenu />} />
      <Route path="/my-table" element={<MyTablePage />} />
      <Route path="/targets" element={<TargetsPage />} />
      <Route path="/childrens" element={<ChildrenPage />} />
      <Route path="/students" element={<StudentsPage />} />
      <Route path="/teacher-class" element={<TeacherClassPage />} />
      <Route path="/principal" element={<PrincipalPage />} />
      <Route path="/owner" element={<OwnerPage />} />
      <Route path="/pray" element={<PrayPage />} />
      <Route path="/shop" element={<ShopPage />} />
      <Route path="/customers" element={<CustomersPage />} />
      <Route path="/partners" element={<PartnersPage />} />
      <Route path="/business" element={<BusinessPage />} />
      <Route path="/relatives" element={<RelativesPage />} />
      <Route path="/travel" element={<TravelPage />} />
      <Route path="/travel-notes" element={<TravelNotesPage />} />
      <Route path="/planning-for-life" element={<PlanningForLifePage />} />
      <Route path="/help" element={<HelpPage />} />
      <Route path="/about" element={<AboutPage />} />
      <Route path="*" element={<Home />} />
    </Routes>
  )
}
