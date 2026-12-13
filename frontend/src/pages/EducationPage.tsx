import React, { useEffect, useState } from 'react';
import api from '../services/api';
import type { PagedResult } from '../types';
import { useSettings } from '../context/SettingsContext';
import { GraduationCap } from 'lucide-react';

interface EducationAnalytics {
  totalRegisteredStudents: number;
  totalEvaluatedStudents: number;
  passedStudents: number;
  failedStudents: number;
  passPercentage?: number;
  averageScore?: number;
}

interface StudentResultItem {
  studentResultId: number;
  studentCode: string;
  studentName: string;
  institutionName: string;
  governorateName: string;
  yearName: string;
  totalScore: number;
  applicableMaxScore: number;
  resultStatus: string;
}

export const EducationPage: React.FC = () => {
  const [analytics, setAnalytics] = useState<EducationAnalytics | null>(null);
  const [results, setResults] = useState<StudentResultItem[]>([]);
  const [loading, setLoading] = useState(true);
  const { t, translateGov, translateTerm, isRtl } = useSettings();

  useEffect(() => {
    const load = async () => {
      try {
        setLoading(true);
        const [aRes, rRes] = await Promise.all([
          api.get<EducationAnalytics>('/education/analytics'),
          api.get<PagedResult<StudentResultItem>>('/education/results', { params: { pageSize: 50 } })
        ]);
        setAnalytics(aRes.data);
        setResults(rRes.data.items);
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
          <GraduationCap className="text-amber-600" size={26} />
          {t('education')}
        </h1>
        <p className="text-sm text-slate-500 dark:text-slate-400">{t('educationSubtitle')}</p>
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
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('registeredStudents')}</div>
                <div className="text-2xl font-bold text-slate-900 dark:text-slate-100 mt-1">{analytics.totalRegisteredStudents}</div>
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('evaluatedResults')}</div>
                <div className="text-2xl font-bold text-slate-900 dark:text-slate-100 mt-1">{analytics.totalEvaluatedStudents}</div>
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('passRate')}</div>
                <div className="text-2xl font-bold text-emerald-600 dark:text-emerald-400 mt-1">{analytics.passPercentage ?? 0}%</div>
              </div>
              <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
                <div className="text-xs font-semibold text-slate-500 dark:text-slate-400">{t('averageScore')}</div>
                <div className="text-2xl font-bold text-blue-600 dark:text-blue-400 mt-1">{analytics.averageScore ?? t('na')}</div>
              </div>
            </div>
          )}

          <div className="bg-white dark:bg-slate-900 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
            <div className="p-4 border-b border-slate-200 dark:border-slate-800 font-bold text-slate-900 dark:text-slate-100">
              {t('recentResults')}
            </div>
            <div className="overflow-x-auto">
              <table className={`w-full text-sm text-slate-600 dark:text-slate-300 ${isRtl ? 'text-right' : 'text-left'}`}>
                <thead className="bg-slate-50 dark:bg-slate-800/50 text-slate-700 dark:text-slate-200 uppercase text-[11px] font-bold">
                  <tr>
                    <th className="py-3 px-4">{t('studentCode')}</th>
                    <th className="py-3 px-4">{t('studentName')}</th>
                    <th className="py-3 px-4">{t('schoolName')}</th>
                    <th className="py-3 px-4">{t('colGovernorate')}</th>
                    <th className="py-3 px-4">{t('academicYear')}</th>
                    <th className="py-3 px-4">{t('score')}</th>
                    <th className="py-3 px-4">{t('status')}</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-200 dark:divide-slate-800">
                  {results.map((r) => (
                    <tr key={r.studentResultId} className="hover:bg-slate-50/50 dark:hover:bg-slate-800/30">
                      <td className="py-3 px-4 font-mono text-xs">{r.studentCode}</td>
                      <td className="py-3 px-4 font-semibold text-slate-900 dark:text-slate-100">{r.studentName}</td>
                      <td className="py-3 px-4">{r.institutionName}</td>
                      <td className="py-3 px-4">{translateGov(r.governorateName)}</td>
                      <td className="py-3 px-4 font-mono text-xs">{r.yearName}</td>
                      <td className="py-3 px-4 font-bold">{r.totalScore} / {r.applicableMaxScore}</td>
                      <td className="py-3 px-4">
                        <span className={`px-2 py-0.5 rounded text-xs font-bold ${
                          r.resultStatus === 'Pass'
                            ? 'bg-emerald-100 dark:bg-emerald-900/40 text-emerald-700 dark:text-emerald-300'
                            : 'bg-rose-100 dark:bg-rose-900/40 text-rose-700 dark:text-rose-300'
                        }`}>
                          {translateTerm(r.resultStatus)}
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
