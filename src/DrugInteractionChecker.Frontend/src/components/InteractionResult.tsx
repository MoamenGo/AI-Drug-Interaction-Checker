import { SeverityBadge } from './SeverityBadge';
import { downloadReport } from '../api/drugApi';
import { FileDown, AlertTriangle, Info, Stethoscope, BookOpen, Loader2 } from 'lucide-react';
import type { InteractionCheckResponse } from '../types';

interface InteractionResultProps {
  result: InteractionCheckResponse | null;
  loading: boolean;
}

export function InteractionResult({ result, loading }: InteractionResultProps) {
  if (loading) {
    return (
      <div className="bg-gray-800/40 backdrop-blur-sm border border-gray-700/50 rounded-2xl p-8">
        <div className="flex items-center justify-center gap-3">
          <Loader2 className="h-6 w-6 text-indigo-400 animate-spin" />
          <p className="text-gray-400 text-lg">Analyzing drug interaction with AI...</p>
        </div>
        <div className="mt-6 space-y-4">
          <div className="h-4 bg-gray-700/50 rounded-full animate-pulse w-3/4" />
          <div className="h-4 bg-gray-700/50 rounded-full animate-pulse w-1/2" />
          <div className="h-4 bg-gray-700/50 rounded-full animate-pulse w-5/6" />
        </div>
      </div>
    );
  }

  if (!result) return null;

  const handleDownloadPdf = async () => {
    try {
      const response = await downloadReport(result.id);
      const blob = new Blob([response.data], { type: 'application/pdf' });
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = url;
      link.download = `interaction-report-${result.drug1}-${result.drug2}.pdf`;
      link.click();
      window.URL.revokeObjectURL(url);
    } catch (error) {
      console.error('Failed to download PDF:', error);
    }
  };

  const isSevere = result.severity === 'Severe' || result.severity === 'Critical';

  return (
    <div
      className={`bg-gray-800/40 backdrop-blur-sm border rounded-2xl p-8 transition-all ${
        isSevere ? 'border-red-500/50 shadow-red-500/10 shadow-lg' : 'border-gray-700/50'
      }`}
    >
      {/* Header */}
      <div className="flex items-center justify-between mb-6">
        <div className="flex items-center gap-4">
          <h3 className="text-xl font-bold text-white">Interaction Result</h3>
          <SeverityBadge severity={result.severity} />
        </div>
        <button
          onClick={handleDownloadPdf}
          className="flex items-center gap-2 px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white rounded-lg transition-colors text-sm font-medium"
        >
          <FileDown className="h-4 w-4" />
          Download PDF
        </button>
      </div>

      {/* Drug pair */}
      <div className="flex items-center gap-3 mb-6 text-lg">
        <span className="font-semibold text-indigo-400">{result.drug1}</span>
        <span className="text-gray-500">+</span>
        <span className="font-semibold text-indigo-400">{result.drug2}</span>
      </div>

      {/* Content sections */}
      <div className="space-y-5">
        {/* Mechanism */}
        <div className="flex items-start gap-3">
          <Info className="h-5 w-5 text-blue-400 mt-0.5 shrink-0" />
          <div>
            <h4 className="text-sm font-semibold text-gray-300 mb-1">Mechanism</h4>
            <p className="text-gray-400 text-sm leading-relaxed">{result.mechanism}</p>
          </div>
        </div>

        {/* Recommendation */}
        <div className="flex items-start gap-3">
          <Stethoscope className="h-5 w-5 text-green-400 mt-0.5 shrink-0" />
          <div>
            <h4 className="text-sm font-semibold text-gray-300 mb-1">Clinical Recommendation</h4>
            <p className="text-gray-400 text-sm leading-relaxed">{result.recommendation}</p>
          </div>
        </div>

        {/* Patient explanation */}
        <div className="flex items-start gap-3">
          <AlertTriangle className="h-5 w-5 text-yellow-400 mt-0.5 shrink-0" />
          <div>
            <h4 className="text-sm font-semibold text-gray-300 mb-1">Patient Explanation</h4>
            <p className="text-gray-400 text-sm leading-relaxed italic">{result.patientExplanation}</p>
          </div>
        </div>

        {/* References */}
        {result.references && result.references.length > 0 && (
          <div className="flex items-start gap-3">
            <BookOpen className="h-5 w-5 text-purple-400 mt-0.5 shrink-0" />
            <div>
              <h4 className="text-sm font-semibold text-gray-300 mb-1">References</h4>
              <ul className="list-disc list-inside text-gray-500 text-xs space-y-1">
                {result.references.map((ref, i) => (
                  <li key={i}>{ref}</li>
                ))}
              </ul>
            </div>
          </div>
        )}
      </div>

      {/* Footer */}
      <div className="mt-6 pt-4 border-t border-gray-700/50 flex items-center justify-between text-xs text-gray-500">
        <span>Checked by: {result.checkedBy}</span>
        <span>{new Date(result.checkedAt).toLocaleString()}</span>
      </div>
    </div>
  );
}
