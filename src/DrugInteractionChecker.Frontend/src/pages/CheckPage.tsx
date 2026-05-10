import { useState } from 'react';
import { DrugSearchInput } from '../components/DrugSearchInput';
import { InteractionResult } from '../components/InteractionResult';
import { useInteractionCheck } from '../hooks/useInteractionCheck';
import { Zap, Shield } from 'lucide-react';
import type { DrugSearchResult } from '../types';

export function CheckPage() {
  const [drug1, setDrug1] = useState('');
  const [drug2, setDrug2] = useState('');
  const [selectedDrug1, setSelectedDrug1] = useState<DrugSearchResult | null>(null);
  const [selectedDrug2, setSelectedDrug2] = useState<DrugSearchResult | null>(null);
  const { check, isChecking, result, error } = useInteractionCheck();

  const handleCheck = () => {
    if (!drug1 || !drug2) return;
    check({
      drug1: selectedDrug1?.name || drug1,
      drug2: selectedDrug2?.name || drug2,
    });
  };

  return (
    <div className="max-w-4xl mx-auto">
      {/* Header */}
      <div className="text-center mb-10">
        <div className="inline-flex items-center justify-center w-16 h-16 rounded-2xl bg-indigo-600/20 mb-4">
          <Shield className="h-8 w-8 text-indigo-400" />
        </div>
        <h1 className="text-3xl font-bold text-white mb-2">Drug Interaction Checker</h1>
        <p className="text-gray-400 text-lg">
          AI-powered drug safety analysis for clinical pharmacists
        </p>
      </div>

      {/* Drug Selection Card */}
      <div className="bg-gray-800/40 backdrop-blur-sm border border-gray-700/50 rounded-2xl p-8 mb-8">
        <div className="grid md:grid-cols-2 gap-6">
          <DrugSearchInput
            label="Drug 1"
            value={drug1}
            onChange={setDrug1}
            onSelect={(d) => { setSelectedDrug1(d); setDrug1(d.name); }}
            placeholder="e.g., Warfarin"
          />
          <DrugSearchInput
            label="Drug 2"
            value={drug2}
            onChange={setDrug2}
            onSelect={(d) => { setSelectedDrug2(d); setDrug2(d.name); }}
            placeholder="e.g., Aspirin"
          />
        </div>

        <button
          onClick={handleCheck}
          disabled={!drug1 || !drug2 || isChecking}
          className="mt-6 w-full py-4 bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700 text-white rounded-xl font-semibold text-lg transition-all disabled:opacity-40 disabled:cursor-not-allowed flex items-center justify-center gap-2 shadow-lg shadow-indigo-500/20"
        >
          <Zap className="h-5 w-5" />
          {isChecking ? 'Analyzing...' : 'Check Interaction'}
        </button>

        {error && (
          <div className="mt-4 p-4 bg-red-900/20 border border-red-500/30 rounded-xl">
            <p className="text-red-400 text-sm">{error.message || 'An error occurred. Please try again.'}</p>
          </div>
        )}
      </div>

      {/* Result */}
      <InteractionResult result={result} loading={isChecking} />
    </div>
  );
}
