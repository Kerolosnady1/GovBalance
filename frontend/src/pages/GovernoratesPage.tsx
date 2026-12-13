import React, { useEffect, useState } from 'react';
import api from '../services/api';
import type { Governorate, PagedResult } from '../types';
import { useSettings } from '../context/SettingsContext';
import { MapPin, Search } from 'lucide-react';

export const GovernoratesPage: React.FC = () => {
  const [governorates, setGovernorates] = useState<Governorate[]>([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const { t, translateGov, isRtl } = useSettings();

  useEffect(() => {
    const fetchGovs = async () => {
      try {
        setLoading(true);
        const res = await api.get<PagedResult<Governorate>>('/governorates', {
          params: { search, pageSize: 50 }
        });
        setGovernorates(res.data.items);
      } catch (err) {
        console.error(err);
      } finally {
        setLoading(false);
      }
    };
    fetchGovs();
  }, [search]);

  return (
    <div className="space-y-6">
      <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-4">
        <div>
          <h1 className="text-2xl font-black text-slate-900 dark:text-slate-100 tracking-tight">
            {t('governorates')}
          </h1>
          <p className="text-sm text-slate-500 dark:text-slate-400">
            {t('govSubtitle')}
          </p>
        </div>

        <div className="relative">
          <Search size={18} className={`absolute top-1/2 -translate-y-1/2 text-slate-400 ${isRtl ? 'right-3' : 'left-3'}`} />
          <input
            type="text"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder={t('searchGovPlaceholder')}
            className={`py-2 bg-white dark:bg-slate-900 border border-slate-200 dark:border-slate-800 rounded-xl text-sm text-slate-900 dark:text-slate-100 focus:outline-none focus:border-blue-500 ${isRtl ? 'pr-9 pl-4' : 'pl-9 pr-4'}`}
          />
        </div>
      </div>

      {loading ? (
        <div className="flex justify-center p-12">
          <div className="w-8 h-8 border-4 border-blue-600 border-t-transparent rounded-full animate-spin"></div>
        </div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-5">
          {governorates.map((g) => (
            <div
              key={g.governorateId}
              className="bg-white dark:bg-slate-900 p-5 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm space-y-4 hover:border-blue-500 transition"
            >
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-2">
                  <div className="p-2 bg-blue-50 dark:bg-blue-950/40 text-blue-600 dark:text-blue-400 rounded-lg">
                    <MapPin size={20} />
                  </div>
                  <h3 className="font-bold text-lg text-slate-900 dark:text-slate-100">{translateGov(g.governorateName)}</h3>
                </div>
                <span className="text-xs bg-slate-100 dark:bg-slate-800 text-slate-700 dark:text-slate-300 px-2 py-1 rounded font-mono">
                  #{g.governorateId}
                </span>
              </div>

              <div className="grid grid-cols-2 gap-3 pt-2 text-xs border-t border-slate-100 dark:border-slate-800">
                <div className="space-y-1">
                  <span className="text-slate-400">{t('areasDistricts')}</span>
                  <p className="font-bold text-sm text-slate-800 dark:text-slate-200">{g.areaCount}</p>
                </div>
                <div className="space-y-1">
                  <span className="text-slate-400">{t('colInstitutions')}</span>
                  <p className="font-bold text-sm text-slate-800 dark:text-slate-200">{g.institutionCount}</p>
                </div>
                <div className="col-span-2 space-y-1 pt-1">
                  <span className="text-slate-400">{t('latestPop')} ({g.latestPopulationYear ?? t('na')})</span>
                  <p className="font-bold text-sm text-blue-600 dark:text-blue-400">
                    {g.latestPopulationCount ? g.latestPopulationCount.toLocaleString() : t('notRecorded')}
                  </p>
                </div>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};
