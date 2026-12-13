import React, { useEffect, useState } from 'react';
import api from '../services/api';
import type { GovernorateComparisonReport, Governorate } from '../types';
import { useSettings } from '../context/SettingsContext';
import { Scale, CheckCircle2, AlertTriangle, Info } from 'lucide-react';
import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
  Legend
} from 'recharts';

export const ComparisonsPage: React.FC = () => {
  const [report, setReport] = useState<GovernorateComparisonReport | null>(null);
  const [allGovs, setAllGovs] = useState<Governorate[]>([]);
  const [selectedIds, setSelectedIds] = useState<number[]>([1, 2, 3]);
  const [loading, setLoading] = useState(false);
  const { t, translateGov, translateTerm, theme, isRtl } = useSettings();

  useEffect(() => {
    const fetchGovList = async () => {
      try {
        const res = await api.get('/governorates?pageSize=50');
        setAllGovs(res.data.items);
      } catch (err) {
        console.error(err);
      }
    };
    fetchGovList();
  }, []);

  const runComparison = async () => {
    if (selectedIds.length === 0) return;
    setLoading(true);
    try {
      const res = await api.post<GovernorateComparisonReport>('/comparisons/governorates', {
        governorateIds: selectedIds
      });
      setReport(res.data);
    } catch (err) {
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    runComparison();
  }, []);

  const toggleGov = (id: number) => {
    setSelectedIds((prev) =>
      prev.includes(id) ? prev.filter((x) => x !== id) : [...prev, id]
    );
  };

  const tooltipStyle = theme === 'dark'
    ? { backgroundColor: '#1e293b', borderColor: '#334155', color: '#f8fafc', borderRadius: '8px' }
    : { backgroundColor: '#ffffff', borderColor: '#e2e8f0', color: '#0f172a', borderRadius: '8px' };

  const localizedChartGovs = report?.governorates.map((g) => ({
    ...g,
    displayName: translateGov(g.governorateName)
  })) || [];

  return (
    <div className="space-y-6">
      {/* Title */}
      <div>
        <h1 className="text-2xl font-black text-slate-900 dark:text-slate-100 tracking-tight flex items-center gap-2">
          <Scale className="text-blue-600" size={26} />
          {t('comparisons')}
        </h1>
        <p className="text-sm text-slate-500 dark:text-slate-400">
          {t('compSubtitle')}
        </p>
      </div>

      {/* Governorate Selector Chips */}
      <div className="bg-white dark:bg-slate-900 p-4 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm space-y-3">
        <label className="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider">
          {t('selectGovPrompt')}
        </label>
        <div className="flex flex-wrap gap-2">
          {allGovs.map((g) => {
            const isSelected = selectedIds.includes(g.governorateId);
            return (
              <button
                key={g.governorateId}
                onClick={() => toggleGov(g.governorateId)}
                className={`px-3 py-1.5 rounded-lg text-xs font-bold transition flex items-center gap-1.5 ${
                  isSelected
                    ? 'bg-blue-600 text-white shadow-sm'
                    : 'bg-slate-100 dark:bg-slate-800 text-slate-600 dark:text-slate-300 hover:bg-slate-200 dark:hover:bg-slate-700'
                }`}
              >
                {isSelected && <CheckCircle2 size={13} />}
                {translateGov(g.governorateName)}
              </button>
            );
          })}
        </div>
        <button
          onClick={runComparison}
          disabled={loading || selectedIds.length === 0}
          className="mt-2 px-5 py-2 bg-blue-700 hover:bg-blue-600 text-white font-bold rounded-lg text-sm shadow transition disabled:opacity-50"
        >
          {loading ? t('analyzing') : t('runAnalysis')}
        </button>
      </div>

      {/* Results Area */}
      {report && (
        <div className="space-y-6">
          {/* Equality Gaps Warning Alert */}
          {report.identifiedGaps.length > 0 && (
            <div className="bg-amber-50 dark:bg-amber-950/30 border border-amber-200 dark:border-amber-900/60 p-5 rounded-xl space-y-3">
              <div className="flex items-center gap-2 text-amber-800 dark:text-amber-400 font-bold text-base">
                <AlertTriangle size={20} />
                <span>{t('gapsTitle')}</span>
              </div>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
                {report.identifiedGaps.map((gap, i) => (
                  <div
                    key={i}
                    className="p-3 bg-white dark:bg-slate-900 border border-amber-200 dark:border-amber-900/40 rounded-lg text-xs space-y-1 shadow-sm"
                  >
                    <div className="flex justify-between font-bold">
                      <span className="text-slate-900 dark:text-slate-100">{translateGov(gap.governorateName)}</span>
                      <span className="text-rose-600 font-mono">-{gap.gapPercentage}% {t('deficitLabel')}</span>
                    </div>
                    <p className="text-slate-500 dark:text-slate-400">
                      {t('indicatorLabel')}: <strong className="text-slate-700 dark:text-slate-300">{translateTerm(gap.indicator)}</strong> ({gap.governorateValue} {t('vsLabel')} {t('nationalAvgLabel')} {gap.nationalAverage})
                    </p>
                  </div>
                ))}
              </div>
            </div>
          )}

          {/* Graphical Comparison */}
          <div className="bg-white dark:bg-slate-900 p-5 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm">
            <h3 className="font-bold text-base text-slate-900 dark:text-slate-100 mb-4">
              {t('compChartTitle')}
            </h3>
            <div className="h-72" dir="ltr">
              <ResponsiveContainer width="100%" height="100%">
                <BarChart data={localizedChartGovs}>
                  <CartesianGrid strokeDasharray="3 3" opacity={0.2} />
                  <XAxis dataKey="displayName" stroke={theme === 'dark' ? '#94a3b8' : '#64748b'} fontSize={12} />
                  <YAxis stroke={theme === 'dark' ? '#94a3b8' : '#64748b'} fontSize={12} />
                  <Tooltip contentStyle={tooltipStyle} />
                  <Legend />
                  <Bar dataKey="hospitalsPer100k" name={t('hospitalsPer100k')} fill="#ef4444" radius={[4, 4, 0, 0]} />
                  <Bar dataKey="schoolsPer100k" name={t('schoolsPer100k')} fill="#3b82f6" radius={[4, 4, 0, 0]} />
                </BarChart>
              </ResponsiveContainer>
            </div>
          </div>

          {/* Full Comparison Table */}
          <div className="bg-white dark:bg-slate-900 rounded-xl border border-slate-200 dark:border-slate-800 shadow-sm overflow-hidden">
            <div className="p-4 border-b border-slate-200 dark:border-slate-800 flex justify-between items-center">
              <h3 className="font-bold text-base text-slate-900 dark:text-slate-100">
                {t('compMatrixTitle')}
              </h3>
              <span className="text-xs text-slate-400">
                {t('basisLabel')}: {report.comparisonBasis}
              </span>
            </div>
            <div className="overflow-x-auto">
              <table className={`w-full text-sm text-slate-600 dark:text-slate-300 ${isRtl ? 'text-right' : 'text-left'}`}>
                <thead className="bg-slate-50 dark:bg-slate-800/50 text-slate-700 dark:text-slate-200 uppercase text-[11px] font-bold tracking-wider">
                  <tr>
                    <th className="py-3 px-4">{t('colGovernorate')}</th>
                    <th className="py-3 px-4">{t('colInstitutions')}</th>
                    <th className="py-3 px-4">{t('hospitalsPer100k')}</th>
                    <th className="py-3 px-4">{t('schoolsPer100k')}</th>
                    <th className="py-3 px-4">{t('colSurgSuccessPct')}</th>
                    <th className="py-3 px-4">{t('colPassRatePct')}</th>
                    <th className="py-3 px-4">{t('colPoliceResPct')}</th>
                    <th className="py-3 px-4">{t('colEmsResponse')}</th>
                    <th className="py-3 px-4">{t('colDataQuality')}</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-slate-200 dark:divide-slate-800">
                  {report.governorates.map((g) => (
                    <tr key={g.governorateId} className="hover:bg-slate-50/50 dark:hover:bg-slate-800/30">
                      <td className="py-3 px-4 font-bold text-slate-900 dark:text-slate-100">{translateGov(g.governorateName)}</td>
                      <td className="py-3 px-4 font-semibold">{g.totalInstitutions}</td>
                      <td className="py-3 px-4 text-rose-600 dark:text-rose-400 font-semibold">{g.hospitalsPer100k ?? t('na')}</td>
                      <td className="py-3 px-4 text-blue-600 dark:text-blue-400 font-semibold">{g.schoolsPer100k ?? t('na')}</td>
                      <td className="py-3 px-4">{g.surgicalSuccessRate != null ? `${g.surgicalSuccessRate}%` : t('na')}</td>
                      <td className="py-3 px-4">{g.educationPassRate != null ? `${g.educationPassRate}%` : t('na')}</td>
                      <td className="py-3 px-4">{g.policeResolutionRate != null ? `${g.policeResolutionRate}%` : t('na')}</td>
                      <td className="py-3 px-4">{g.averageAmbulanceResponseMinutes != null ? `${g.averageAmbulanceResponseMinutes} ${t('minShort')}` : t('na')}</td>
                      <td className="py-3 px-4">
                        <div className="flex items-center gap-2">
                          <div className="w-16 h-2 bg-slate-200 dark:bg-slate-700 rounded-full overflow-hidden">
                            <div
                              className="h-full bg-emerald-500 rounded-full"
                              style={{ width: `${g.dataCompletenessPercentage}%` }}
                            ></div>
                          </div>
                          <span className="text-xs font-mono">{g.dataCompletenessPercentage}%</span>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>

          {/* Academic Metric Definitions Card */}
          <div className="bg-slate-50 dark:bg-slate-900/60 p-5 rounded-xl border border-slate-200 dark:border-slate-800 space-y-3">
            <h4 className="text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider flex items-center gap-1.5">
              <Info size={14} className="text-blue-500" />
              {t('methodologyTitle')}
            </h4>
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-3 text-xs">
              {report.metricDefinitions.map((m) => (
                <div key={m.metricKey} className="p-3 bg-white dark:bg-slate-900 rounded-lg border border-slate-200 dark:border-slate-800 space-y-1">
                  <div className="font-bold text-blue-900 dark:text-blue-400">{translateTerm(m.metricName)}</div>
                  <div className="font-mono text-slate-600 dark:text-slate-300 text-[11px] bg-slate-100 dark:bg-slate-800 p-1 rounded" dir="ltr">
                    {m.formulaOrDefinition}
                  </div>
                  <p className="text-slate-400 text-[11px]">{m.caveat}</p>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
