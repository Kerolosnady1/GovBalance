import React, { useEffect, useState } from 'react';
import api from '../services/api';
import type { PagedResult } from '../types';
import { useSettings } from '../context/SettingsContext';
import { ListTree, Layers } from 'lucide-react';

interface ServiceTypeItem {
  serviceTypeId: number;
  serviceName: string;
  serviceCategory: string;
  description?: string;
  assignedInstitutionCount: number;
}

export const ServicesPage: React.FC = () => {
  const [services, setServices] = useState<ServiceTypeItem[]>([]);
  const [loading, setLoading] = useState(true);
  const { t, translateTerm } = useSettings();

  useEffect(() => {
    const load = async () => {
      try {
        setLoading(true);
        const res = await api.get<PagedResult<ServiceTypeItem>>('/services', { params: { pageSize: 50 } });
        setServices(res.data.items);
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
          <ListTree className="text-blue-600" size={26} />
          {t('services')}
        </h1>
        <p className="text-sm text-slate-500 dark:text-slate-400">{t('servicesSubtitle')}</p>
      </div>

      {loading ? (
        <div className="flex justify-center p-12">
          <div className="w-8 h-8 border-4 border-blue-600 border-t-transparent rounded-full animate-spin"></div>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
          {services.map((s) => (
            <div
              key={s.serviceTypeId}
              className="bg-white dark:bg-slate-900 p-5 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm space-y-3 hover:border-blue-500 transition"
            >
              <div className="flex items-start justify-between gap-2">
                <div className="flex items-center gap-2.5">
                  <div className="p-2 bg-blue-50 dark:bg-blue-950/40 text-blue-600 dark:text-blue-400 rounded-lg">
                    <Layers size={18} />
                  </div>
                  <h3 className="font-bold text-base text-slate-900 dark:text-slate-100">{s.serviceName}</h3>
                </div>
                <span className="px-2.5 py-0.5 rounded-full text-[11px] font-bold bg-blue-100 dark:bg-blue-900/40 text-blue-700 dark:text-blue-300 shrink-0">
                  {translateTerm(s.serviceCategory)}
                </span>
              </div>
              <p className="text-xs text-slate-500 dark:text-slate-400">{s.description || t('na')}</p>
              <div className="pt-3 border-t border-slate-100 dark:border-slate-800 flex items-center justify-between text-xs">
                <span className="text-slate-400">{t('assignedInstitutions')}</span>
                <span className="font-bold text-sm text-blue-600 dark:text-blue-400">{s.assignedInstitutionCount}</span>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};
