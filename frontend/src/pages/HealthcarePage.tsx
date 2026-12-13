import React, { useEffect, useState } from 'react';
import api from '../services/api';
import type { PagedResult } from '../types';
import { useSettings } from '../context/SettingsContext';
import { HeartPulse, CheckCircle2, XCircle, Clock } from 'lucide-react';

interface HealthcareAnalytics {
  totalSurgeries: number;
  successfulSurgeries: number;
  unsuccessfulSurgeries: number;
  unknownOrOtherOutcomes: number;
  successRate?: number;
  failureRate?: number;
}

interface SurgeryItem {
  surgeryId: number;
  surgeryDate: string;
  institutionName: string;
  governorateName: string;
  surgeryTypeName: string;
  outcomeName: string;
}

export const HealthcarePage: React.FC = () => {
  const [analytics, setAnalytics] = useState<HealthcareAnalytics | null>(null);
  const [surgeries, setSurgeries] = useState<SurgeryItem[]>([]);
  const [loading, setLoading] = useState(true);
  const { t, translateGov, translateTerm, isRtl } = useSettings();

  useEffect(() => {
    const load = async () => {
      try {
        setLoading(true);
        const [aRes, sRes] = await Promise.all([
          api.get<HealthcareAnalytics>('/healthcare/analytics'),
          api.get<PagedResult<SurgeryItem>>('/healthcare/surgeries', { params: { pageSize: 50 } })
        ]);
        setAnalytics(aRes.data);
        setSurgeries(sRes.data.items);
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
          <HeartPulse className="text-rose-600" size={26} />
          {t('healthcare')}
        </h1>
        <p className="text-sm text-slate-500 dark:text-slate-400">{t('healthcareSubtitle')}</p>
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
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('totalSurgeries')}</div>
                <div className="text-2xl font-bold text-slate-900 dark:text-slate-100 mt-1">{analytics.totalSurgeries}</div>
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm flex items-center justify-between">
                <div>
                  <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('successfulSurgeries')}</div>
                  <div className="text-2xl font-bold text-emerald-600 dark:text-emerald-400 mt-1">
                    {analytics.successfulSurgeries} ({analytics.successRate ?? 0}%)
                  </div>
                </div>
                <CheckCircle2 className="text-emerald-500" size={24} />
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm flex items-center justify-between">
                <div>
                  <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('unsuccessfulSurgeries')}</div>
                  <div className="text-2xl font-bold text-rose-600 dark:text-rose-400 mt-1">
                    {analytics.unsuccessfulSurgeries} ({analytics.failureRate ?? 0}%)
                  </div>
                </div>
                <XCircle className="text-rose-500" size={24} />
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm flex items-center justify-between">
                <div>
                  <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('followUpSurgeries')}</div>
                  <div className="text-2xl font-bold text-amber-600 dark:text-amber-400 mt-1">{analytics.unknownOrOtherOutcomes}</div>
                </div>
                <Clock className="text-amber-500" size={24} />
              </div>
            </div>
          )}

          <div className="bg-white dark:bg-slate-900 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
            <div className="p-4 border-b border-slate-200 dark:border-slate-800 font-bold text-slate-900 dark:text-slate-100">
              {t('recentSurgeries')}
            </div>
            <div className="overflow-x-auto">
              <table className={`w-full text-sm text-slate-600 dark:text-slate-300 ${isRtl ? 'text-right' : 'text-left'}`}>
                <thead className="bg-slate-50 dark:bg-slate-800/50 text-slate-700 dark:text-slate-200 uppercase text-[11px] font-bold">
                  <tr>
                    <th className="py-3 px-4">{t('date')}</th>
                    <th className="py-3 px-4">{t('hospitalName')}</th>
                    <th className="py-3 px-4">{t('colGovernorate')}</th>
                    <th className="py-3 px-4">{t('surgeryType')}</th>
                    <th className="py-3 px-4">{t('status')}</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-200 dark:divide-slate-800">
                  {surgeries.map((s) => (
                    <tr key={s.surgeryId} className="hover:bg-slate-50/50 dark:hover:bg-slate-800/30">
                      <td className="py-3 px-4 font-mono text-xs">{s.surgeryDate}</td>
                      <td className="py-3 px-4 font-semibold text-slate-900 dark:text-slate-100">{s.institutionName}</td>
                      <td className="py-3 px-4">{translateGov(s.governorateName)}</td>
                      <td className="py-3 px-4">{s.surgeryTypeName}</td>
                      <td className="py-3 px-4">
                        <span className={`px-2 py-0.5 rounded text-xs font-bold ${
                          s.outcomeName === 'Successful'
                            ? 'bg-emerald-100 dark:bg-emerald-900/40 text-emerald-700 dark:text-emerald-300'
                            : s.outcomeName === 'Unsuccessful'
                              ? 'bg-rose-100 dark:bg-rose-900/40 text-rose-700 dark:text-rose-300'
                              : 'bg-amber-100 dark:bg-amber-900/40 text-amber-700 dark:text-amber-300'
                        }`}>
                          {translateTerm(s.outcomeName)}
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
