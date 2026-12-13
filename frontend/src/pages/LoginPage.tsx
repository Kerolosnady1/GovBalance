import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { useSettings } from '../context/SettingsContext';
import api from '../services/api';
import type { AuthResponse } from '../types';
import { AlertCircle, Globe, Moon, Sun } from 'lucide-react';

export const LoginPage: React.FC = () => {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const { login } = useAuth();
  const { t, theme, setTheme, language, setLanguage, isRtl } = useSettings();
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setLoading(true);

    try {
      const res = await api.post<AuthResponse>('/auth/login', { email, password });
      login(res.data.accessToken, res.data.refreshToken, res.data.user);
      navigate('/');
    } catch (err: any) {
      setError(err.response?.data?.error || t('loginError'));
    } finally {
      setLoading(false);
    }
  };

  const setDemoCredentials = (roleEmail: string) => {
    setEmail(roleEmail);
    setPassword('Password123!');
  };

  return (
    <div className="min-h-screen bg-slate-100 dark:bg-slate-900 flex flex-col justify-center items-center p-4 transition-colors">
      <div className="max-w-md w-full bg-white dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-2xl shadow-2xl p-8 space-y-6">
        <div className="flex items-center justify-end gap-2">
          <button
            type="button"
            onClick={() => setTheme(theme === 'dark' ? 'light' : 'dark')}
            className="flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg text-xs font-semibold text-slate-600 dark:text-slate-300 bg-slate-100 dark:bg-slate-700/60 hover:bg-slate-200 dark:hover:bg-slate-700 transition"
          >
            {theme === 'dark' ? <Sun size={15} /> : <Moon size={15} />}
            <span>{theme === 'dark' ? t('lightMode') : t('darkMode')}</span>
          </button>
          <button
            type="button"
            onClick={() => setLanguage(language === 'en' ? 'ar' : 'en')}
            className="flex items-center gap-1.5 px-2.5 py-1.5 rounded-lg text-xs font-semibold text-slate-600 dark:text-slate-300 bg-slate-100 dark:bg-slate-700/60 hover:bg-slate-200 dark:hover:bg-slate-700 transition"
          >
            <Globe size={15} />
            <span>{language === 'en' ? 'عربي' : 'English'}</span>
          </button>
        </div>

        <div className="text-center space-y-2">
          <div className="inline-flex items-center justify-center w-14 h-14 rounded-2xl bg-blue-600 text-white font-black text-2xl shadow-lg">
            G
          </div>
          <h1 className="text-2xl font-black text-slate-900 dark:text-white tracking-tight">{t('loginTitle')}</h1>
          <p className="text-sm text-slate-500 dark:text-slate-400">{t('loginSubtitle')}</p>
        </div>

        {error && (
          <div className="p-3 bg-rose-50 dark:bg-rose-950/40 border border-rose-200 dark:border-rose-800 rounded-xl text-rose-700 dark:text-rose-300 text-xs flex items-center gap-2">
            <AlertCircle size={16} className="shrink-0" />
            <span>{error}</span>
          </div>
        )}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold text-slate-700 dark:text-slate-300 mb-1">{t('emailLabel')}</label>
            <input
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
              dir="ltr"
              className="w-full px-3 py-2.5 bg-slate-50 dark:bg-slate-900/60 border border-slate-300 dark:border-slate-700 rounded-xl text-sm text-slate-900 dark:text-white focus:outline-none focus:border-blue-500 transition"
              placeholder={t('emailPlaceholder')}
            />
          </div>

          <div>
            <label className="block text-xs font-semibold text-slate-700 dark:text-slate-300 mb-1">{t('passwordLabel')}</label>
            <input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
              dir="ltr"
              className="w-full px-3 py-2.5 bg-slate-50 dark:bg-slate-900/60 border border-slate-300 dark:border-slate-700 rounded-xl text-sm text-slate-900 dark:text-white focus:outline-none focus:border-blue-500 transition"
              placeholder="••••••••"
            />
          </div>

          <button
            type="submit"
            disabled={loading}
            className="w-full py-3 px-4 bg-blue-600 hover:bg-blue-500 text-white font-bold rounded-xl text-sm shadow-md transition disabled:opacity-50"
          >
            {loading ? t('authenticating') : t('signIn')}
          </button>
        </form>

        {/* Demo Fast-Login helper buttons */}
        <div className="border-t border-slate-200 dark:border-slate-700/60 pt-4 space-y-2">
          <p className="text-[11px] font-semibold text-slate-500 dark:text-slate-400 uppercase tracking-wider text-center">
            {t('demoSelector')}
          </p>
          <div className="grid grid-cols-2 gap-2 text-xs">
            <button
              type="button"
              onClick={() => setDemoCredentials('superadmin@govbalance.gov.eg')}
              className={`p-2 bg-slate-100 dark:bg-slate-900/40 hover:bg-slate-200 dark:hover:bg-slate-700/60 text-slate-700 dark:text-slate-300 border border-slate-200 dark:border-slate-700 rounded-lg truncate ${isRtl ? 'text-right' : 'text-left'}`}
            >
              👑 {t('roleSuperAdmin')}
            </button>
            <button
              type="button"
              onClick={() => setDemoCredentials('nationaladmin@govbalance.gov.eg')}
              className={`p-2 bg-slate-100 dark:bg-slate-900/40 hover:bg-slate-200 dark:hover:bg-slate-700/60 text-slate-700 dark:text-slate-300 border border-slate-200 dark:border-slate-700 rounded-lg truncate ${isRtl ? 'text-right' : 'text-left'}`}
            >
              🏛️ {t('roleNationalAdmin')}
            </button>
            <button
              type="button"
              onClick={() => setDemoCredentials('cairo.admin@govbalance.gov.eg')}
              className={`p-2 bg-slate-100 dark:bg-slate-900/40 hover:bg-slate-200 dark:hover:bg-slate-700/60 text-slate-700 dark:text-slate-300 border border-slate-200 dark:border-slate-700 rounded-lg truncate ${isRtl ? 'text-right' : 'text-left'}`}
            >
              🏢 {t('roleCairoAdmin')}
            </button>
            <button
              type="button"
              onClick={() => setDemoCredentials('hospital.manager@govbalance.gov.eg')}
              className={`p-2 bg-slate-100 dark:bg-slate-900/40 hover:bg-slate-200 dark:hover:bg-slate-700/60 text-slate-700 dark:text-slate-300 border border-slate-200 dark:border-slate-700 rounded-lg truncate ${isRtl ? 'text-right' : 'text-left'}`}
            >
              🏥 {t('roleHospitalMgr')}
            </button>
            <button
              type="button"
              onClick={() => setDemoCredentials('dataentry@govbalance.gov.eg')}
              className={`p-2 bg-slate-100 dark:bg-slate-900/40 hover:bg-slate-200 dark:hover:bg-slate-700/60 text-slate-700 dark:text-slate-300 border border-slate-200 dark:border-slate-700 rounded-lg truncate ${isRtl ? 'text-right' : 'text-left'}`}
            >
              ✍️ {t('roleDataEntry')}
            </button>
            <button
              type="button"
              onClick={() => setDemoCredentials('analyst@govbalance.gov.eg')}
              className={`p-2 bg-slate-100 dark:bg-slate-900/40 hover:bg-slate-200 dark:hover:bg-slate-700/60 text-slate-700 dark:text-slate-300 border border-slate-200 dark:border-slate-700 rounded-lg truncate ${isRtl ? 'text-right' : 'text-left'}`}
            >
              📊 {t('roleAnalyst')}
            </button>
          </div>
        </div>
      </div>
    </div>
  );
};
