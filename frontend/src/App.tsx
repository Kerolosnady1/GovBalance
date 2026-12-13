import React, { Suspense, lazy } from 'react';
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import { SettingsProvider } from './context/SettingsContext';
import { AppShell } from './components/AppShell';
import { LoginPage } from './pages/LoginPage';

const DashboardPage = lazy(() => import('./pages/DashboardPage').then((m) => ({ default: m.DashboardPage })));
const GovernoratesPage = lazy(() => import('./pages/GovernoratesPage').then((m) => ({ default: m.GovernoratesPage })));
const InstitutionsPage = lazy(() => import('./pages/InstitutionsPage').then((m) => ({ default: m.InstitutionsPage })));
const ServicesPage = lazy(() => import('./pages/ServicesPage').then((m) => ({ default: m.ServicesPage })));
const HealthcarePage = lazy(() => import('./pages/HealthcarePage').then((m) => ({ default: m.HealthcarePage })));
const EducationPage = lazy(() => import('./pages/EducationPage').then((m) => ({ default: m.EducationPage })));
const PolicePage = lazy(() => import('./pages/PolicePage').then((m) => ({ default: m.PolicePage })));
const AmbulancePage = lazy(() => import('./pages/AmbulancePage').then((m) => ({ default: m.AmbulancePage })));
const StatisticsPage = lazy(() => import('./pages/StatisticsPage').then((m) => ({ default: m.StatisticsPage })));
const ComparisonsPage = lazy(() => import('./pages/ComparisonsPage').then((m) => ({ default: m.ComparisonsPage })));
const ReportsPage = lazy(() => import('./pages/ReportsPage').then((m) => ({ default: m.ReportsPage })));
const UsersPage = lazy(() => import('./pages/UsersPage').then((m) => ({ default: m.UsersPage })));
const SettingsPage = lazy(() => import('./pages/SettingsPage').then((m) => ({ default: m.SettingsPage })));

const PageLoader: React.FC = () => (
  <div className="flex items-center justify-center min-h-[50vh]">
    <div className="w-8 h-8 border-4 border-blue-600 border-t-transparent rounded-full animate-spin"></div>
  </div>
);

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
          <Suspense fallback={<PageLoader />}>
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
          </Suspense>
        </SettingsProvider>
      </AuthProvider>
    </BrowserRouter>
  );
};

export default App;
