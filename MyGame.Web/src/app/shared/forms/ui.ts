import type { AbstractControl } from '@angular/forms';

export const ui = {
  input:
    'block w-full rounded-lg border border-zinc-700/60 bg-zinc-900/70 px-4 py-2 text-xl text-zinc-100 ' +
    'placeholder:text-zinc-500 shadow-sm outline-none transition ' +
    'focus:border-neon-500/70 focus:ring-2 focus:ring-neon-500/20 ' +
    'disabled:cursor-not-allowed disabled:bg-zinc-800/50 disabled:text-zinc-500',
  label: 'mb-1 block text-sm font-medium tracking-wide text-zinc-400',
  btn:
    'inline-flex items-center justify-center gap-2 rounded-lg px-4 py-2 text-xl font-medium ' +
    'transition disabled:cursor-not-allowed disabled:opacity-40 cursor-pointer select-none',
  btnPrimary:
    'bg-neon-500 text-white font-bold shadow-[0_2px_14px_rgb(192_38_211_/_0.45)] ' +
    'hover:bg-neon-400 hover:shadow-[0_2px_18px_rgb(217_70_239_/_0.6)] active:scale-[0.97]',
  btnSecondary:
    'border border-zinc-600/60 bg-zinc-800/50 text-zinc-200 ' +
    'hover:border-neon-500/60 hover:bg-zinc-700/50 hover:text-neon-200 active:scale-[0.97]',
  btnDanger:
    'bg-rose-600 text-zinc-100 font-bold shadow-[0_2px_14px_rgb(225_29_72_/_0.35)] ' +
    'hover:bg-rose-500 hover:shadow-[0_2px_18px_rgb(244_63_94_/_0.5)] active:scale-[0.97]',
  alert: 'rounded-lg border px-3 py-2 text-sm',
  alertError: 'border-rose-500/40 bg-rose-500/10 text-rose-300',
  card: 'rounded-xl border border-white/10 bg-zinc-900/70 p-4 text-zinc-100 shadow-xl backdrop-blur-sm',
};

export function inputClass(control: AbstractControl | null): string {
  const invalid = !!control && control.invalid && control.touched;
  return invalid
    ? `${ui.input} border-rose-500/60 bg-rose-500/5 focus:border-rose-500 focus:ring-rose-500/20`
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
