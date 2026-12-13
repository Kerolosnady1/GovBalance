import React, { useEffect, useState } from 'react';
import api from '../services/api';
import { useSettings } from '../context/SettingsContext';
import { Settings, Save, CheckCircle2 } from 'lucide-react';

interface GradingConfig {
  defaultMaxScore: number;
  defaultPassingThreshold: number;
}

export const SettingsPage: React.FC = () => {
  const [maxScore, setMaxScore] = useState(100);
  const [passingThreshold, setPassingThreshold] = useState(50);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [saved, setSaved] = useState(false);
  const { t } = useSettings();

  useEffect(() => {
    const load = async () => {
      try {
        setLoading(true);
        const res = await api.get<GradingConfig>('/settings/grading');
        setMaxScore(res.data.defaultMaxScore);
        setPassingThreshold(res.data.defaultPassingThreshold);
      } catch (err) {
        console.error(err);
      } finally {
        setLoading(false);
      }
    };
    load();
  }, []);

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    setSaving(true);
    setSaved(false);
    try {
      await api.put('/settings/grading', {
        defaultMaxScore: Number(maxScore),
        defaultPassingThreshold: Number(passingThreshold)
      });
      setSaved(true);
    } catch (err) {
      console.error(err);
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="space-y-6 max-w-2xl">
      <div>
        <h1 className="text-2xl font-black text-slate-900 dark:text-slate-100 tracking-tight flex items-center gap-2">
          <Settings className="text-blue-600" size={26} />
          {t('settings')}
        </h1>
        <p className="text-sm text-slate-500 dark:text-slate-400">{t('settingsSubtitle')}</p>
      </div>

      {loading ? (
        <div className="flex justify-center p-12">
          <div className="w-8 h-8 border-4 border-blue-600 border-t-transparent rounded-full animate-spin"></div>
        </div>
      ) : (
        <form
          onSubmit={handleSave}
          className="bg-white dark:bg-slate-900 p-6 rounded-2xl border border-slate-200 dark:border-slate-800 shadow-sm space-y-5"
        >
          <div>
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
              {t('defaultMaxScore')}
            </label>
            <input
              type="number"
              min={1}
              step="0.5"
              value={maxScore}
              onChange={(e) => setMaxScore(Number(e.target.value))}
              className="w-full px-3 py-2.5 bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-xl text-sm text-slate-900 dark:text-slate-100 focus:outline-none focus:border-blue-500"
            />
          </div>

          <div>
            <label className="block text-xs font-bold text-slate-700 dark:text-slate-300 mb-1.5">
              {t('defaultPassingThreshold')}
            </label>
            <input
              type="number"
              min={0}
              max={maxScore}
              step="0.5"
              value={passingThreshold}
              onChange={(e) => setPassingThreshold(Number(e.target.value))}
              className="w-full px-3 py-2.5 bg-slate-50 dark:bg-slate-800 border border-slate-200 dark:border-slate-700 rounded-xl text-sm text-slate-900 dark:text-slate-100 focus:outline-none focus:border-blue-500"
            />
          </div>

          <div className="pt-4 border-t border-slate-200 dark:border-slate-800 flex items-center gap-4">
            <button
              type="submit"
              disabled={saving}
              className="flex items-center gap-2 px-5 py-2.5 bg-blue-600 hover:bg-blue-500 text-white font-bold rounded-xl text-sm shadow transition disabled:opacity-50"
            >
              <Save size={16} />
              <span>{saving ? t('saving') : t('saveSettings')}</span>
            </button>
            {saved && (
              <span className="text-xs text-emerald-600 dark:text-emerald-400 font-bold flex items-center gap-1">
                <CheckCircle2 size={14} /> {t('settingsSaved')}
              </span>
            )}
          </div>
        </form>
      )}
    </div>
  );
};
