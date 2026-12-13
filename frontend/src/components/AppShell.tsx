import React, { useState } from 'react';
import { Outlet, Link, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useSettings } from '../context/SettingsContext';
import {
  LayoutDashboard,
  MapPin,
  Building2,
  ListTree,
  HeartPulse,
  GraduationCap,
  ShieldCheck,
  Ambulance,
  BarChart3,
  Scale,
  FileSpreadsheet,
  Users,
  Settings,
  LogOut,
  Moon,
  Sun,
  Globe,
  Menu,
  X
} from 'lucide-react';

export const AppShell: React.FC = () => {
  const { user, logout } = useAuth();
  const { t, translateTerm, theme, setTheme, language, setLanguage, isRtl } = useSettings();
  const location = useLocation();
  const navigate = useNavigate();
  const [sidebarOpen, setSidebarOpen] = useState(false);

  const navItems = [
    { path: '/', label: t('dashboard'), icon: LayoutDashboard },
    { path: '/governorates', label: t('governorates'), icon: MapPin },
    { path: '/institutions', label: t('institutions'), icon: Building2 },
    { path: '/services', label: t('services'), icon: ListTree },
    { path: '/healthcare', label: t('healthcare'), icon: HeartPulse },
    { path: '/education', label: t('education'), icon: GraduationCap },
    { path: '/police', label: t('police'), icon: ShieldCheck },
    { path: '/ambulance', label: t('ambulance'), icon: Ambulance },
    { path: '/statistics', label: t('statistics'), icon: BarChart3 },
    { path: '/comparisons', label: t('comparisons'), icon: Scale },
    { path: '/reports', label: t('reports'), icon: FileSpreadsheet },
    ...(user?.role === 'Super Admin' || user?.role === 'National Administrator'
      ? [
          { path: '/users', label: t('users'), icon: Users },
          { path: '/settings', label: t('settings'), icon: Settings }
        ]
      : [])
  ];

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <div className={`min-h-screen flex flex-col md:flex-row bg-slate-50 dark:bg-slate-950 text-slate-900 dark:text-slate-100 ${isRtl ? 'font-sans' : ''}`}>
      {/* Mobile Top Header */}
      <header className="md:hidden flex items-center justify-between p-4 bg-white dark:bg-slate-900 border-b border-slate-200 dark:border-slate-800">
        <div className="flex items-center gap-2">
          <div className="w-8 h-8 rounded-lg bg-blue-600 flex items-center justify-center text-white font-bold text-lg shadow-sm">
            G
          </div>
          <span className="font-bold text-lg text-blue-900 dark:text-blue-400">{t('brandName')}</span>
        </div>
        <button
          onClick={() => setSidebarOpen(!sidebarOpen)}
          className="p-2 text-slate-600 dark:text-slate-300 rounded-lg hover:bg-slate-100 dark:hover:bg-slate-800"
        >
          {sidebarOpen ? <X size={24} /> : <Menu size={24} />}
        </button>
      </header>

      {/* Sidebar Navigation */}
      <aside
        className={`fixed md:sticky top-0 z-40 h-screen w-64 bg-white dark:bg-slate-900 border-r dark:border-slate-800 border-slate-200 flex flex-col transition-transform duration-200 ease-in-out ${
          sidebarOpen ? 'translate-x-0' : '-translate-x-full md:translate-x-0'
        } ${isRtl ? 'right-0 md:border-l md:border-r-0' : 'left-0'}`}
      >
        <div className="p-5 border-b border-slate-200 dark:border-slate-800 flex items-center gap-3">
          <div className="w-9 h-9 rounded-xl bg-blue-700 flex items-center justify-center text-white font-black text-xl shadow-md">
            G
          </div>
          <div>
            <h1 className="font-extrabold text-base tracking-tight text-blue-950 dark:text-blue-200">{t('brandName')}</h1>
            <p className="text-xs text-slate-500 dark:text-slate-400">{t('brandSubtitle')}</p>
          </div>
        </div>

        <nav className="flex-1 overflow-y-auto px-3 py-4 space-y-1">
          {navItems.map((item) => {
            const Icon = item.icon;
            const active = location.pathname === item.path;
            return (
              <Link
                key={item.path}
                to={item.path}
                onClick={() => setSidebarOpen(false)}
                className={`flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-colors ${
                  active
                    ? 'bg-blue-600 text-white shadow-sm'
                    : 'text-slate-700 dark:text-slate-300 hover:bg-slate-100 dark:hover:bg-slate-800'
                }`}
              >
                <Icon size={18} />
                <span>{item.label}</span>
              </Link>
            );
          })}
        </nav>

        {/* User Info & Preferences */}
        <div className="p-4 border-t border-slate-200 dark:border-slate-800 space-y-3">
          <div className="flex items-center justify-between">
            <button
              onClick={() => setTheme(theme === 'dark' ? 'light' : 'dark')}
              className="flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg text-xs font-semibold text-slate-600 dark:text-slate-300 hover:bg-slate-100 dark:hover:bg-slate-800 transition"
              title={t('toggleTheme')}
            >
              {theme === 'dark' ? <Sun size={16} /> : <Moon size={16} />}
              <span>{theme === 'dark' ? t('lightMode') : t('darkMode')}</span>
            </button>
            <button
              onClick={() => setLanguage(language === 'en' ? 'ar' : 'en')}
              className="flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg text-xs font-semibold text-slate-600 dark:text-slate-300 hover:bg-slate-100 dark:hover:bg-slate-800 transition"
              title={t('toggleLanguage')}
            >
              <Globe size={15} />
              <span>{language === 'en' ? 'عربي' : 'English'}</span>
            </button>
          </div>

          <div className="flex items-center justify-between pt-2">
            <div className="truncate">
              <p className="text-xs font-bold truncate text-slate-900 dark:text-slate-100">{user?.fullName}</p>
              <p className="text-[10px] text-blue-600 dark:text-blue-400 font-medium truncate">{user?.role ? translateTerm(user.role) : ''}</p>
            </div>
            <button
              onClick={handleLogout}
              className="p-2 text-rose-600 dark:text-rose-400 hover:bg-rose-50 dark:hover:bg-rose-950/30 rounded-lg transition"
              title={t('logout')}
            >
              <LogOut size={18} />
            </button>
          </div>
        </div>
      </aside>

      {/* Main Content Area */}
      <main className="flex-1 overflow-y-auto p-4 md:p-8">
        <Outlet />
      </main>
    </div>
  );
};
