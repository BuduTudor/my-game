import type { AbstractControl } from '@angular/forms';

export const ui = {
  input:
    'block w-full rounded-md border border-gray-300 bg-white px-3 py-2 text-xl text-gray-900 ' +
    'placeholder:text-gray-400 shadow-sm outline-none transition ' +
    'focus:border-blue-500 focus:ring-2 focus:ring-blue-500/25 ' +
    'disabled:cursor-not-allowed disabled:bg-gray-100',
  label: 'mb-1 block text-sm font-medium',
  btn:
    'inline-flex items-center justify-center gap-2 rounded-md px-4 py-2 text-sm font-medium ' +
    'transition disabled:cursor-not-allowed disabled:opacity-50 cursor-pointer text-xl',
  btnPrimary: 'bg-blue-600 text-white hover:bg-blue-400',
  btnSecondary: 'border border-gray-300 bg-gray-800 text-white hover:bg-gray-500',
  btnDanger: 'bg-red-600 text-white hover:bg-red-700',
  alert: 'rounded-md border px-3 py-2 text-sm',
  alertError: 'border-red-200 bg-red-50 text-red-700',
  card: 'rounded-lg border border-white/15 bg-white p-4 text-gray-900 shadow-lg',
};

export function inputClass(control: AbstractControl | null): string {
  const invalid = !!control && control.invalid && control.touched;
  return invalid
    ? `${ui.input} border-2 border-red-400 focus:border-red-500 focus:ring-red-500/25`
    : ui.input;
}

export function btnClass(type: 'primary' | 'secondary' | 'danger'): string {
  const variant = type === 'primary'
    ? ui.btnPrimary
    : type === 'secondary'
    ? ui.btnSecondary
    : ui.btnDanger;

  return `${ui.btn} ${variant}`
}
