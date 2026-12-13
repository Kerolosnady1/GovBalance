import React, { useState } from 'react';
import api from '../services/api';
import { useSettings } from '../context/SettingsContext';
import { FileSpreadsheet, Download, CheckCircle2 } from 'lucide-react';

export const ReportsPage: React.FC = () => {
  const [reportType, setReportType] = useState('governorate');
  const [format, setFormat] = useState('pdf');
  const [downloading, setDownloading] = useState(false);
  const [downloaded, setDownloaded] = useState(false);
  const { t, isRtl } = useSettings();

  const handleDownload = async () => {
    setDownloading(true);
    setDownloaded(false);
    try {
      const response = await api.post(
        '/reports/export',
        { reportType, format },
        { responseType: 'blob' }
      );

      const contentType = String(response.headers['content-type'] || 'application/octet-stream');
      const blob = new Blob([response.data], { type: contentType });
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', `GovBalance_${reportType}_${new Date().toISOString().slice(0, 10)}.${format === 'excel' ? 'xlsx' : format}`);
      document.body.appendChild(link);
      link.click();
      link.remove();
      setDownloaded(true);
    } catch (err) {
      console.error('Failed to export report:', err);
    } finally {
      setDownloading(false);
    }
  };

  return (
    <div className="space-y-6 max-w-4xl">
      <div>
        <h1 className="text-2xl font-black text-slate-900 dark:text-slate-100 tracking-tight flex items-center gap-2">
          <FileSpreadsheet className="text-blue-600" size={26} />
          {t('reports')}
        </h1>
        <p className="text-sm text-slate-500 dark:text-slate-400">
          {t('reportsSubtitle')}
        </p>
      </div>

      <div className="bg-white dark:bg-slate-900 p-6 rounded-2xl border border-slate-200 dark:border-slate-800 shadow-sm space-y-6">
        {/* Report Type Selector */}
        <div>
          <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-2">
            {t('step1Domain')}
          </label>
          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-3">
            {[
              { id: 'governorate', label: t('repGov') },
              { id: 'institution', label: t('repInst') },
              { id: 'healthcare', label: t('repHealth') },
              { id: 'education', label: t('repEdu') },
              { id: 'police', label: t('repPolice') },
              { id: 'ambulance', label: t('repAmb') }
            ].map((r) => (
              <button
                key={r.id}
                type="button"
                onClick={() => setReportType(r.id)}
                className={`p-3 rounded-xl border text-sm font-semibold transition flex items-center justify-between ${isRtl ? 'text-right' : 'text-left'} ${
                  reportType === r.id
                    ? 'border-blue-600 bg-blue-50/50 dark:bg-blue-950/30 text-blue-700 dark:text-blue-300'
                    : 'border-slate-200 dark:border-slate-800 text-slate-700 dark:text-slate-300 hover:bg-slate-50 dark:hover:bg-slate-800/50'
                }`}
              >
                <span>{r.label}</span>
                {reportType === r.id && <CheckCircle2 size={16} className="text-blue-600 shrink-0" />}
              </button>
            ))}
          </div>
        </div>

        {/* Format Selector */}
        <div>
          <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 uppercase tracking-wider mb-2">
            {t('step2Format')}
          </label>
          <div className="grid grid-cols-3 gap-3 max-w-md">
            {[
              { id: 'pdf', label: t('fmtPdf') },
              { id: 'xlsx', label: t('fmtXlsx') },
              { id: 'csv', label: t('fmtCsv') }
            ].map((f) => (
              <button
                key={f.id}
                type="button"
                onClick={() => setFormat(f.id)}
                className={`p-3 rounded-xl border text-center text-sm font-bold transition ${
                  format === f.id
                    ? 'border-blue-600 bg-blue-600 text-white shadow-sm'
                    : 'border-slate-200 dark:border-slate-800 text-slate-700 dark:text-slate-300 hover:bg-slate-50 dark:hover:bg-slate-800/50'
                }`}
              >
                {f.label}
              </button>
            ))}
          </div>
        </div>

        {/* Action Button */}
        <div className="pt-4 border-t border-slate-200 dark:border-slate-800 flex items-center gap-4">
          <button
            onClick={handleDownload}
            disabled={downloading}
            className="flex items-center gap-2 px-6 py-3 bg-blue-600 hover:bg-blue-500 text-white font-bold rounded-xl text-sm shadow-md transition disabled:opacity-50"
          >
            <Download size={18} />
            <span>{downloading ? t('compilingReport') : `${t('downloadBtn')} ${format.toUpperCase()}`}</span>
          </button>
          {downloaded && (
            <span className="text-xs text-emerald-600 dark:text-emerald-400 font-bold flex items-center gap-1">
              <CheckCircle2 size={14} /> {t('reportSuccess')}
            </span>
          )}
        </div>
      </div>
    </div>
  );
};
