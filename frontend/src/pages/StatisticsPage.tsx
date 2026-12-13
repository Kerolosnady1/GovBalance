import React, { useEffect, useState } from 'react';
import api from '../services/api';
import type { PagedResult } from '../types';
import { useSettings } from '../context/SettingsContext';
import { BarChart3 } from 'lucide-react';

interface StatisticalRecordItem {
  recordId: number;
  metricValue: number;
  institutionName: string;
  governorateName: string;
  serviceName: string;
  metricName: string;
  unitOfMeasure: string;
  periodName: string;
}

export const StatisticsPage: React.FC = () => {
  const [records, setRecords] = useState<StatisticalRecordItem[]>([]);
  const [loading, setLoading] = useState(true);
  const { t, translateGov, isRtl } = useSettings();

  useEffect(() => {
    const load = async () => {
      try {
        setLoading(true);
        const res = await api.get<PagedResult<StatisticalRecordItem>>('/statistics/records', { params: { pageSize: 100 } });
        setRecords(res.data.items);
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
          <BarChart3 className="text-blue-600" size={26} />
          {t('statistics')}
        </h1>
        <p className="text-sm text-slate-500 dark:text-slate-400">{t('statisticsSubtitle')}</p>
      </div>

      {loading ? (
        <div className="flex justify-center p-12">
          <div className="w-8 h-8 border-4 border-blue-600 border-t-transparent rounded-full animate-spin"></div>
        </div>
      ) : (
        <div className="bg-white dark:bg-slate-900 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
          <div className="overflow-x-auto">
            <table className={`w-full text-sm text-slate-600 dark:text-slate-300 ${isRtl ? 'text-right' : 'text-left'}`}>
              <thead className="bg-slate-50 dark:bg-slate-800/50 text-slate-700 dark:text-slate-200 uppercase text-[11px] font-bold">
                <tr>
                  <th className="py-3 px-4">{t('reportingPeriod')}</th>
                  <th className="py-3 px-4">{t('colGovernorate')}</th>
                  <th className="py-3 px-4">{t('colInstName')}</th>
                  <th className="py-3 px-4">{t('metricName')}</th>
                  <th className="py-3 px-4">{t('metricValue')}</th>
                  <th className="py-3 px-4">{t('unitOfMeasure')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-200 dark:divide-slate-800">
                {records.map((r) => (
                  <tr key={r.recordId} className="hover:bg-slate-50/50 dark:hover:bg-slate-800/30">
                    <td className="py-3 px-4 font-mono text-xs">{r.periodName}</td>
                    <td className="py-3 px-4 font-semibold">{translateGov(r.governorateName)}</td>
                    <td className="py-3 px-4 text-slate-900 dark:text-slate-100">{r.institutionName}</td>
                    <td className="py-3 px-4">{r.metricName}</td>
                    <td className="py-3 px-4 font-bold text-blue-600 dark:text-blue-400">{r.metricValue}</td>
                    <td className="py-3 px-4 text-xs text-slate-400">{r.unitOfMeasure}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
};
