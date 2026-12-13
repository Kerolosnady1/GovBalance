import React, { useEffect, useState } from 'react';
import api from '../services/api';
import type { Institution, PagedResult } from '../types';
import { useSettings } from '../context/SettingsContext';
import { Search } from 'lucide-react';

export const InstitutionsPage: React.FC = () => {
  const [institutions, setInstitutions] = useState<Institution[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const { t, translateGov, translateTerm, isRtl } = useSettings();

  useEffect(() => {
    const fetchInstitutions = async () => {
      try {
        setLoading(true);
        const res = await api.get<PagedResult<Institution>>('/institutions', {
          params: { search, pageSize: 200 }
        });
        setInstitutions(res.data.items);
      } catch (err) {
        console.error(err);
      } finally {
        setLoading(false);
      }
    };
    fetchInstitutions();
  }, [search]);

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 className="text-2xl font-black text-slate-900 dark:text-slate-100 tracking-tight">
            {t('institutions')}
          </h1>
          <p className="text-sm text-slate-500 dark:text-slate-400">
            {t('instSubtitle')}
          </p>
        </div>

        <div className="relative">
          <Search size={18} className={`absolute top-1/2 -translate-y-1/2 text-slate-400 ${isRtl ? 'right-3' : 'left-3'}`} />
          <input
            type="text"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder={t('searchInstPlaceholder')}
            className={`py-2 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded-xl text-sm text-slate-900 dark:text-slate-100 focus:outline-none focus:border-blue-500 ${isRtl ? 'pr-9 pl-4' : 'pl-9 pr-4'}`}
          />
        </div>
      </div>

      {loading ? (
        <div className="flex justify-center p-12">
          <div className="w-8 h-8 border-4 border-blue-600 border-t-transparent rounded-full animate-spin"></div>
        </div>
      ) : (
        <div className="bg-white dark:bg-slate-900 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
          <div className="overflow-x-auto">
            <table className={`w-full text-sm text-slate-600 dark:text-slate-300 ${isRtl ? 'text-right' : 'text-left'}`}>
              <thead className="bg-slate-50 dark:bg-slate-800/50 text-slate-700 dark:text-slate-200 uppercase text-[11px] font-bold tracking-wider">
                <tr>
                  <th className="py-3 px-4">{t('colInstName')}</th>
                  <th className="py-3 px-4">{t('colTypeSector')}</th>
                  <th className="py-3 px-4">{t('colLocation')}</th>
                  <th className="py-3 px-4">{t('colEstablished')}</th>
                  <th className="py-3 px-4">{t('colServices')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-200 dark:divide-slate-800">
                {institutions.map((inst) => (
                  <tr key={inst.institutionId} className="hover:bg-slate-50/50 dark:hover:bg-slate-800/30 transition">
                    <td className="py-3.5 px-4">
                      <div className="font-bold text-slate-900 dark:text-slate-100">{inst.institutionName}</div>
                      <div className="text-xs text-slate-400 truncate max-w-xs">{inst.address}</div>
                    </td>
                    <td className="py-3.5 px-4">
                      <div className="font-medium text-slate-800 dark:text-slate-200">{translateTerm(inst.institutionTypeName)}</div>
                      <span className="inline-block px-2 py-0.5 mt-1 rounded text-[10px] font-bold bg-blue-100 dark:bg-blue-900/40 text-blue-700 dark:text-blue-300">
                        {translateTerm(inst.sector)}
                      </span>
                    </td>
                    <td className="py-3.5 px-4">
                      <div className="font-semibold text-slate-800 dark:text-slate-200">{translateGov(inst.governorateName)}</div>
                      <div className="text-xs text-slate-400">{inst.areaName}</div>
                    </td>
                    <td className="py-3.5 px-4 font-mono text-xs text-slate-500 dark:text-slate-400">
                      {inst.establishmentDate}
                    </td>
                    <td className="py-3.5 px-4 font-bold text-blue-600 dark:text-blue-400">
                      {inst.serviceCount} {t('assignedSuffix')}
                    </td>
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
