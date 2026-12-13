import React, { useEffect, useState } from 'react';
import api from '../services/api';
import type { PagedResult, User } from '../types';
import { useSettings } from '../context/SettingsContext';
import { Users } from 'lucide-react';

export const UsersPage: React.FC = () => {
  const [users, setUsers] = useState<User[]>([]);
  const [loading, setLoading] = useState(true);
  const { t, translateGov, translateTerm, isRtl } = useSettings();

  useEffect(() => {
    const load = async () => {
      try {
        setLoading(true);
        const res = await api.get<PagedResult<User>>('/users', { params: { pageSize: 50 } });
        setUsers(res.data.items);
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
          <Users className="text-blue-600" size={26} />
          {t('users')}
        </h1>
        <p className="text-sm text-slate-500 dark:text-slate-400">{t('usersSubtitle')}</p>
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
                  <th className="py-3 px-4">{t('fullName')}</th>
                  <th className="py-3 px-4">{t('email')}</th>
                  <th className="py-3 px-4">{t('role')}</th>
                  <th className="py-3 px-4">{t('assignedScope')}</th>
                  <th className="py-3 px-4">{t('status')}</th>
                </tr>
              </thead>
              <tbody className="divide-y divide-slate-200 dark:divide-slate-800">
                {users.map((u) => (
                  <tr key={u.id} className="hover:bg-slate-50/50 dark:hover:bg-slate-800/30">
                    <td className="py-3 px-4 font-bold text-slate-900 dark:text-slate-100">{u.fullName}</td>
                    <td className="py-3 px-4 font-mono text-xs" dir="ltr">{u.email}</td>
                    <td className="py-3 px-4">
                      <span className="px-2 py-0.5 rounded text-xs font-bold bg-blue-100 dark:bg-blue-900/40 text-blue-700 dark:text-blue-300">
                        {translateTerm(u.role)}
                      </span>
                    </td>
                    <td className="py-3 px-4 text-xs">
                      {u.assignedInstitutionName
                        ? `${translateGov(u.assignedGovernorateName || '')} — ${u.assignedInstitutionName}`
                        : u.assignedGovernorateName
                          ? translateGov(u.assignedGovernorateName)
                          : t('nationalScope')}
                    </td>
                    <td className="py-3 px-4">
                      <span className={`px-2 py-0.5 rounded text-xs font-bold ${
                        u.isActive
                          ? 'bg-emerald-100 dark:bg-emerald-900/40 text-emerald-700 dark:text-emerald-300'
                          : 'bg-rose-100 dark:bg-rose-900/40 text-rose-700 dark:text-rose-300'
                      }`}>
                        {u.isActive ? t('active') : t('inactive')}
                      </span>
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
