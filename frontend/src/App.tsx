import React from 'react';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import { SettingsProvider } from './context/SettingsContext';
import { AppShell } from './components/AppShell';
import { LoginPage } from './pages/LoginPage';
import { DashboardPage } from './pages/DashboardPage';
import { GovernoratesPage } from './pages/GovernoratesPage';
import { InstitutionsPage } from './pages/InstitutionsPage';
import { ServicesPage } from './pages/ServicesPage';
import { HealthcarePage } from './pages/HealthcarePage';
import { EducationPage } from './pages/EducationPage';
import { PolicePage } from './pages/PolicePage';
import { AmbulancePage } from './pages/AmbulancePage';
import { StatisticsPage } from './pages/StatisticsPage';
import { ComparisonsPage } from './pages/ComparisonsPage';
import { ReportsPage } from './pages/ReportsPage';
import { UsersPage } from './pages/UsersPage';
import { SettingsPage } from './pages/SettingsPage';

const ProtectedRoute: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { isAuthenticated } = useAuth();
  if (!isAuthenticated) return <Navigate to="/login" replace />;
  return <>{children}</>;
};

export const App: React.FC = () => {
  return (
    <BrowserRouter>
      <AuthProvider>
        <SettingsProvider>
          <Routes>
            <Route path="/login" element={<LoginPage />} />
            <Route
              path="/"
              element={
                <ProtectedRoute>
                  <AppShell />
                </ProtectedRoute>
              }
            >
              <Route index element={<DashboardPage />} />
              <Route path="governorates" element={<GovernoratesPage />} />
              <Route path="institutions" element={<InstitutionsPage />} />
              <Route path="services" element={<ServicesPage />} />
              <Route path="healthcare" element={<HealthcarePage />} />
              <Route path="education" element={<EducationPage />} />
              <Route path="police" element={<PolicePage />} />
              <Route path="ambulance" element={<AmbulancePage />} />
              <Route path="statistics" element={<StatisticsPage />} />
              <Route path="comparisons" element={<ComparisonsPage />} />
              <Route path="reports" element={<ReportsPage />} />
              <Route path="users" element={<UsersPage />} />
              <Route path="settings" element={<SettingsPage />} />
              <Route path="*" element={<Navigate to="/" replace />} />
            </Route>
          </Routes>
        </SettingsProvider>
      </AuthProvider>
    </BrowserRouter>
  );
};

export default App;
