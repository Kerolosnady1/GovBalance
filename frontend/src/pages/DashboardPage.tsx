import React, { useEffect, useState } from 'react';
import api from '../services/api';
import type { NationalDashboard } from '../types';
import { useSettings } from '../context/SettingsContext';
import {
  Building2,
  Users,
  Activity,
  HeartPulse,
  GraduationCap,
  Ambulance,
  TrendingUp,
  AlertCircle
} from 'lucide-react';
import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
  PieChart,
  Pie,
  Cell,
  Legend
} from 'recharts';

export const DashboardPage: React.FC = () => {
  const [data, setData] = useState<NationalDashboard | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const { t, translateGov, translateTerm, theme, isRtl } = useSettings();

  useEffect(() => {
    const fetchDashboard = async () => {
      try {
        setLoading(true);
        const res = await api.get<NationalDashboard>('/dashboard/national');
        setData(res.data);
      } catch (err: any) {
        setError(err.message || t('dashboardErrorMsg'));
      } finally {
        setLoading(false);
      }
    };
    fetchDashboard();
  }, []);

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[60vh]">
        <div className="w-10 h-10 border-4 border-blue-600 border-t-transparent rounded-full animate-spin"></div>
      </div>
    );
  }

  if (error || !data) {
    return (
      <div className="p-6 bg-rose-50 dark:bg-rose-950/20 border border-rose-200 dark:border-rose-900 rounded-xl text-rose-700 dark:text-rose-400 flex items-center gap-3">
        <AlertCircle size={24} />
        <div>
          <h3 className="font-bold">{t('dashboardErrorTitle')}</h3>
          <p className="text-sm">{error}</p>
        </div>
      </div>
    );
  }

  const COLORS = ['#2563eb', '#10b981', '#f59e0b', '#ef4444', '#8b5cf6', '#06b6d4'];
  const tooltipStyle = theme === 'dark'
    ? { backgroundColor: '#1e293b', borderColor: '#334155', color: '#f8fafc', borderRadius: '8px' }
    : { backgroundColor: '#ffffff', borderColor: '#e2e8f0', color: '#0f172a', borderRadius: '8px' };

  const localizedSummaries = data.governorateSummaries.map((g) => ({
    ...g,
    displayName: translateGov(g.governorateName)
  }));

  const localizedDistribution = data.institutionDistribution.map((d) => ({
    ...d,
    displaySector: translateTerm(d.sector)
  }));

  const kpis = [
    { label: t('totalGov'), value: data.totalGovernorates, icon: Building2, color: 'text-blue-600 dark:text-blue-400 bg-blue-50 dark:bg-blue-950/40' },
    { label: t('totalInst'), value: data.totalInstitutions, icon: Activity, color: 'text-emerald-600 dark:text-emerald-400 bg-emerald-50 dark:bg-emerald-950/40' },
    { label: t('totalPop'), value: data.totalCoveredPopulation.toLocaleString(), icon: Users, color: 'text-indigo-600 dark:text-indigo-400 bg-indigo-50 dark:bg-indigo-950/40' },
    { label: t('surgRate'), value: data.nationalSurgicalSuccessRate != null ? `${data.nationalSurgicalSuccessRate}%` : t('na'), icon: HeartPulse, color: 'text-rose-600 dark:text-rose-400 bg-rose-50 dark:bg-rose-950/40' },
    { label: t('passRate'), value: data.nationalEducationPassRate != null ? `${data.nationalEducationPassRate}%` : t('na'), icon: GraduationCap, color: 'text-amber-600 dark:text-amber-400 bg-amber-50 dark:bg-amber-950/40' },
    { label: t('ambTime'), value: data.nationalAvgAmbulanceResponseMinutes != null ? `${data.nationalAvgAmbulanceResponseMinutes} ${t('minUnit')}` : t('na'), icon: Ambulance, color: 'text-cyan-600 dark:text-cyan-400 bg-cyan-50 dark:bg-cyan-950/40' }
  ];

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div>
        <h1 className="text-2xl font-black text-slate-900 dark:text-slate-100 tracking-tight">
          {t('dashboard')}
        </h1>
        <p className="text-sm text-slate-500 dark:text-slate-400">
          {t('dashboardSubtitle')}
        </p>
      </div>

      {/* KPI Cards Grid */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-6 gap-4">
        {kpis.map((kpi, idx) => {
          const Icon = kpi.icon;
          return (
            <div
              key={idx}
              className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm flex flex-col justify-between"
            >
              <div className="flex items-center justify-between mb-2">
                <span className="text-xs font-semibold text-slate-500 dark:text-slate-400">{kpi.label}</span>
                <div className={`p-2 rounded-lg ${kpi.color}`}>
                  <Icon size={18} />
                </div>
              </div>
              <div className="text-xl font-bold text-slate-900 dark:text-slate-100">{kpi.value}</div>
            </div>
          );
        })}
      </div>

      {/* Visual Analytics Charts */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Governorate Institutions Chart */}
        <div className="bg-white dark:bg-slate-900 p-5 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
          <h2 className="text-base font-bold text-slate-900 dark:text-slate-100 mb-4 flex items-center gap-2">
            <TrendingUp size={18} className="text-blue-600" />
            {t('chartInstPer100k')}
          </h2>
          <div className="h-72" dir="ltr">
            <ResponsiveContainer width="100%" height="100%">
              <BarChart data={localizedSummaries}>
                <CartesianGrid strokeDasharray="3 3" opacity={0.2} />
                <XAxis dataKey="displayName" stroke={theme === 'dark' ? '#94a3b8' : '#64748b'} fontSize={11} />
                <YAxis stroke={theme === 'dark' ? '#94a3b8' : '#64748b'} fontSize={12} />
                <Tooltip contentStyle={tooltipStyle} />
                <Bar dataKey="institutionsPer100k" name={t('chartInstPer100kSeries')} fill="#3b82f6" radius={[4, 4, 0, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </div>
        </div>

        {/* Institution Distribution Pie Chart */}
        <div className="bg-white dark:bg-slate-900 p-5 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
          <h2 className="text-base font-bold text-slate-900 dark:text-slate-100 mb-4 flex items-center gap-2">
            <Activity size={18} className="text-emerald-600" />
            {t('chartInstBySector')}
          </h2>
          <div className="h-72" dir="ltr">
            <ResponsiveContainer width="100%" height="100%">
              <PieChart>
                <Pie
                  data={localizedDistribution}
                  dataKey="count"
                  nameKey="displaySector"
                  cx="50%"
                  cy="50%"
                  outerRadius={85}
                  label
                >
                  {localizedDistribution.map((_, index) => (
                    <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                  ))}
                </Pie>
                <Tooltip contentStyle={tooltipStyle} />
                <Legend />
              </PieChart>
            </ResponsiveContainer>
          </div>
        </div>
      </div>

      {/* Governorate Overview Table */}
      <div className="bg-white dark:bg-slate-900 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
        <div className="p-5 border-b border-slate-200 dark:border-slate-800">
          <h2 className="text-base font-bold text-slate-900 dark:text-slate-100">
            {t('govOverviewTableTitle')}
          </h2>
        </div>
        <div className="overflow-x-auto">
          <table className={`w-full text-sm text-slate-600 dark:text-slate-300 ${isRtl ? 'text-right' : 'text-left'}`}>
            <thead className="bg-slate-50 dark:bg-slate-800/50 text-slate-700 dark:text-slate-200 uppercase text-[11px] font-bold tracking-wider">
              <tr>
                <th className="py-3 px-4">{t('name')}</th>
                <th className="py-3 px-4">{t('colPopulation')}</th>
                <th className="py-3 px-4">{t('colInstitutions')}</th>
                <th className="py-3 px-4">{t('colPer100k')}</th>
                <th className="py-3 px-4">{t('colSurgSuccess')}</th>
                <th className="py-3 px-4">{t('colEduPass')}</th>
                <th className="py-3 px-4">{t('colPoliceRes')}</th>
                <th className="py-3 px-4">{t('colAvgEms')}</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-slate-200 dark:divide-slate-800">
              {data.governorateSummaries.map((g) => (
                <tr key={g.governorateId} className="hover:bg-slate-50/50 dark:hover:bg-slate-800/30 transition">
                  <td className="py-3 px-4 font-bold text-slate-900 dark:text-slate-100">{translateGov(g.governorateName)}</td>
                  <td className="py-3 px-4">{g.populationCount ? g.populationCount.toLocaleString() : t('na')}</td>
                  <td className="py-3 px-4 font-semibold">{g.totalInstitutions}</td>
                  <td className="py-3 px-4 text-blue-600 dark:text-blue-400 font-semibold">{g.institutionsPer100k ?? t('na')}</td>
                  <td className="py-3 px-4">{g.surgicalSuccessRate != null ? `${g.surgicalSuccessRate}%` : t('na')}</td>
                  <td className="py-3 px-4">{g.educationPassRate != null ? `${g.educationPassRate}%` : t('na')}</td>
                  <td className="py-3 px-4">{g.policeResolutionRate != null ? `${g.policeResolutionRate}%` : t('na')}</td>
                  <td className="py-3 px-4">{g.avgAmbulanceResponseMinutes != null ? `${g.avgAmbulanceResponseMinutes} ${t('minShort')}` : t('na')}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};
