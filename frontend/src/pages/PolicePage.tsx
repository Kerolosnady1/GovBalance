import React, { useEffect, useState } from 'react';
import api from '../services/api';
import type { PagedResult } from '../types';
import { useSettings } from '../context/SettingsContext';
import { ShieldCheck } from 'lucide-react';

interface PoliceAnalytics {
  totalReports: number;
  resolvedReports: number;
  underInvestigationReports: number;
  unresolvedReports: number;
  resolutionPercentage?: number;
}

interface PoliceReportItem {
  policeReportId: number;
  reportDate: string;
  reportCategory: string;
  reportStatus: string;
  policeStationName: string;
  governorateName: string;
}

export const PolicePage: React.FC = () => {
  const [analytics, setAnalytics] = useState<PoliceAnalytics | null>(null);
  const [reports, setReports] = useState<PoliceReportItem[]>([]);
  const [loading, setLoading] = useState(true);
  const { t, translateGov, translateTerm, isRtl } = useSettings();

  useEffect(() => {
    const load = async () => {
      try {
        setLoading(true);
        const [aRes, rRes] = await Promise.all([
          api.get<PoliceAnalytics>('/police/analytics'),
          api.get<PagedResult<PoliceReportItem>>('/police/reports', { params: { pageSize: 50 } })
        ]);
        setAnalytics(aRes.data);
        setReports(rRes.data.items);
      } catch (err) {
        console.error(err);
      } finally {
        setLoading(false);
      }
    };
    load();
  }, []);

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-black text-slate-900 dark:text-slate-100 tracking-tight flex items-center gap-2">
          <ShieldCheck className="text-indigo-600" size={26} />
          {t('police')}
        </h1>
        <p className="text-sm text-slate-500 dark:text-slate-400">{t('policeSubtitle')}</p>
      </div>

      {loading ? (
        <div className="flex justify-center p-12">
          <div className="w-8 h-8 border-4 border-blue-600 border-t-transparent rounded-full animate-spin"></div>
        </div>
      ) : (
        <>
          {analytics && (
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('totalReports')}</div>
                <div className="text-2xl font-bold text-slate-900 dark:text-slate-100 mt-1">{analytics.totalReports}</div>
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('resolvedReports')}</div>
                <div className="text-2xl font-bold text-emerald-600 dark:text-emerald-400 mt-1">{analytics.resolvedReports}</div>
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('underInvestigation')}</div>
                <div className="text-2xl font-bold text-amber-600 dark:text-amber-400 mt-1">{analytics.underInvestigationReports}</div>
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('resolutionRate')}</div>
                <div className="text-2xl font-bold text-blue-600 dark:text-blue-400 mt-1">{analytics.resolutionPercentage ?? 0}%</div>
              </div>
            </div>
          )}

          <div className="bg-white dark:bg-slate-900 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
            <div className="p-4 border-b border-slate-200 dark:border-slate-800 font-bold text-slate-900 dark:text-slate-100">
              {t('recentReports')}
            </div>
            <div className="overflow-x-auto">
              <table className={`w-full text-sm text-slate-600 dark:text-slate-300 ${isRtl ? 'text-right' : 'text-left'}`}>
                <thead className="bg-slate-50 dark:bg-slate-800/50 text-slate-700 dark:text-slate-200 uppercase text-[11px] font-bold">
                  <tr>
                    <th className="py-3 px-4">{t('date')}</th>
                    <th className="py-3 px-4">{t('policeStation')}</th>
                    <th className="py-3 px-4">{t('colGovernorate')}</th>
                    <th className="py-3 px-4">{t('reportCategory')}</th>
                    <th className="py-3 px-4">{t('status')}</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-200 dark:divide-slate-800">
                  {reports.map((r) => (
                    <tr key={r.policeReportId} className="hover:bg-slate-50/50 dark:hover:bg-slate-800/30">
                      <td className="py-3 px-4 font-mono text-xs">{r.reportDate}</td>
                      <td className="py-3 px-4 font-semibold text-slate-900 dark:text-slate-100">{r.policeStationName}</td>
                      <td className="py-3 px-4">{translateGov(r.governorateName)}</td>
                      <td className="py-3 px-4">{r.reportCategory}</td>
                      <td className="py-3 px-4">
                        <span className={`px-2 py-0.5 rounded text-xs font-bold ${
                          r.reportStatus === 'Resolved'
                            ? 'bg-emerald-100 dark:bg-emerald-900/40 text-emerald-700 dark:text-emerald-300'
                            : r.reportStatus === 'Under Investigation'
                              ? 'bg-amber-100 dark:bg-amber-900/40 text-amber-700 dark:text-amber-300'
                              : 'bg-rose-100 dark:bg-rose-900/40 text-rose-700 dark:text-rose-300'
                        }`}>
                          {translateTerm(r.reportStatus)}
                        </span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </>
      )}
    </div>
  );
};
