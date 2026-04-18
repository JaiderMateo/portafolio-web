import { useReducedMotion as useFrReduced } from 'framer-motion'

export function useReducedMotion() {
  return useFrReduced() ?? false
}
