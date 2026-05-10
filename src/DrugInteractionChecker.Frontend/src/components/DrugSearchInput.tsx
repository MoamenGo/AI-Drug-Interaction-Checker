import { useState, useRef, useEffect } from 'react';
import { useDrugSearch } from '../hooks/useDrugSearch';
import { Search, Pill, Loader2 } from 'lucide-react';
import type { DrugSearchResult } from '../types';

interface DrugSearchInputProps {
  label: string;
  value: string;
  onSelect: (drug: DrugSearchResult) => void;
  onChange: (value: string) => void;
  placeholder?: string;
}

export function DrugSearchInput({ label, value, onSelect, onChange, placeholder }: DrugSearchInputProps) {
  const [isOpen, setIsOpen] = useState(false);
  const { results, isLoading } = useDrugSearch(value);
  const wrapperRef = useRef<HTMLDivElement>(null);

  // Close dropdown on outside click
  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (wrapperRef.current && !wrapperRef.current.contains(event.target as Node)) {
        setIsOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  return (
    <div ref={wrapperRef} className="relative">
      <label className="block text-sm font-medium text-gray-300 mb-2">{label}</label>
      <div className="relative">
        <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-gray-500" />
        <input
          type="text"
          value={value}
          onChange={(e) => {
            onChange(e.target.value);
            setIsOpen(true);
          }}
          onFocus={() => setIsOpen(true)}
          placeholder={placeholder || 'Type drug name...'}
          className="w-full pl-10 pr-10 py-3 bg-gray-800/50 border border-gray-700 rounded-xl text-white placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent transition-all"
        />
        {isLoading && (
          <Loader2 className="absolute right-3 top-1/2 -translate-y-1/2 h-4 w-4 text-indigo-400 animate-spin" />
        )}
      </div>

      {/* Dropdown */}
      {isOpen && results.length > 0 && (
        <div className="absolute z-50 w-full mt-2 bg-gray-800 border border-gray-700 rounded-xl shadow-2xl overflow-hidden max-h-64 overflow-y-auto">
          {results.map((drug, index) => (
            <button
              key={`${drug.name}-${index}`}
              onClick={() => {
                onSelect(drug);
                onChange(drug.name);
                setIsOpen(false);
              }}
              className="w-full px-4 py-3 text-left hover:bg-gray-700/60 transition-colors flex items-start gap-3 border-b border-gray-700/50 last:border-0"
            >
              <Pill className="h-5 w-5 text-indigo-400 mt-0.5 shrink-0" />
              <div>
                <p className="text-sm font-medium text-white">{drug.name}</p>
                {drug.genericName && (
                  <p className="text-xs text-gray-400">{drug.genericName}</p>
                )}
                {drug.drugClass && (
                  <p className="text-xs text-gray-500 mt-0.5">{drug.drugClass}</p>
                )}
              </div>
            </button>
          ))}
        </div>
      )}
    </div>
  );
}
