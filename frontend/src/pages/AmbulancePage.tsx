import React, { useEffect, useState } from 'react';
import api from '../services/api';
import type { PagedResult } from '../types';
import { useSettings } from '../context/SettingsContext';
import { Ambulance } from 'lucide-react';

interface AmbulanceAnalytics {
  totalIncidents: number;
  completedIncidents: number;
  cancelledIncidents: number;
  unableToRespondIncidents: number;
  averageResponseTimeMinutes?: number;
}

interface AmbulanceIncidentItem {
  incidentId: number;
  incidentDate: string;
  incidentType: string;
  responseTimeMinutes?: number;
  incidentStatus: string;
  ambulanceCenterName: string;
  governorateName: string;
}

export const AmbulancePage: React.FC = () => {
  const [analytics, setAnalytics] = useState<AmbulanceAnalytics | null>(null);
  const [incidents, setIncidents] = useState<AmbulanceIncidentItem[]>([]);
  const [loading, setLoading] = useState(true);
  const { t, translateGov, translateTerm, isRtl } = useSettings();

  useEffect(() => {
    const load = async () => {
      try {
        setLoading(true);
        const [aRes, iRes] = await Promise.all([
          api.get<AmbulanceAnalytics>('/ambulance/analytics'),
          api.get<PagedResult<AmbulanceIncidentItem>>('/ambulance/incidents', { params: { pageSize: 50 } })
        ]);
        setAnalytics(aRes.data);
        setIncidents(iRes.data.items);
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
          <Ambulance className="text-cyan-600" size={26} />
          {t('ambulance')}
        </h1>
        <p className="text-sm text-slate-500 dark:text-slate-400">{t('ambulanceSubtitle')}</p>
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
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('totalIncidents')}</div>
                <div className="text-2xl font-bold text-slate-900 dark:text-slate-100 mt-1">{analytics.totalIncidents}</div>
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('completedIncidents')}</div>
                <div className="text-2xl font-bold text-emerald-600 dark:text-emerald-400 mt-1">{analytics.completedIncidents}</div>
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('unableToRespond')}</div>
                <div className="text-2xl font-bold text-rose-600 dark:text-rose-400 mt-1">{analytics.unableToRespondIncidents}</div>
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('ambTime')}</div>
                <div className="text-2xl font-bold text-cyan-600 dark:text-cyan-400 mt-1">
                  {analytics.averageResponseTimeMinutes != null ? `${analytics.averageResponseTimeMinutes} ${t('minUnit')}` : t('na')}
                </div>
              </div>
            </div>
          )}

          <div className="bg-white dark:bg-slate-900 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
            <div className="p-4 border-b border-slate-200 dark:border-slate-800 font-bold text-slate-900 dark:text-slate-100">
              {t('recentIncidents')}
            </div>
            <div className="overflow-x-auto">
              <table className={`w-full text-sm text-slate-600 dark:text-slate-300 ${isRtl ? 'text-right' : 'text-left'}`}>
                <thead className="bg-slate-50 dark:bg-slate-800/50 text-slate-700 dark:text-slate-200 uppercase text-[11px] font-bold">
                  <tr>
                    <th className="py-3 px-4">{t('date')}</th>
                    <th className="py-3 px-4">{t('ambulanceCenter')}</th>
                    <th className="py-3 px-4">{t('colGovernorate')}</th>
                    <th className="py-3 px-4">{t('incidentType')}</th>
                    <th className="py-3 px-4">{t('responseTime')}</th>
                    <th className="py-3 px-4">{t('status')}</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-200 dark:divide-slate-800">
                  {incidents.map((i) => (
                    <tr key={i.incidentId} className="hover:bg-slate-50/50 dark:hover:bg-slate-800/30">
                      <td className="py-3 px-4 font-mono text-xs">{i.incidentDate}</td>
                      <td className="py-3 px-4 font-semibold text-slate-900 dark:text-slate-100">{i.ambulanceCenterName}</td>
                      <td className="py-3 px-4">{translateGov(i.governorateName)}</td>
                      <td className="py-3 px-4">{i.incidentType}</td>
                      <td className="py-3 px-4 font-mono text-xs">
                        {i.responseTimeMinutes != null ? `${i.responseTimeMinutes} ${t('minUnit')}` : t('na')}
                      </td>
                      <td className="py-3 px-4">
                        <span className={`px-2 py-0.5 rounded text-xs font-bold ${
                          i.incidentStatus === 'Completed'
                            ? 'bg-emerald-100 dark:bg-emerald-900/40 text-emerald-700 dark:text-emerald-300'
                            : i.incidentStatus === 'Cancelled'
                              ? 'bg-amber-100 dark:bg-amber-900/40 text-amber-700 dark:text-amber-300'
                              : 'bg-rose-100 dark:bg-rose-900/40 text-rose-700 dark:text-rose-300'
                        }`}>
                          {translateTerm(i.incidentStatus)}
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
