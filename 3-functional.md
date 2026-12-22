Код после изменений
```js
import { storage } from "../utils/storage";
import { resetMetrikaFlag } from "./metrika";

const DELAY = 1000;
const EXPIRATION_TIME = 1800000;
const LS_TIME_ON_SITE = "timeOnSite";

// Чистые функции
const hasVisitExpired = ({ lastVisitTime = 0 }, now) => now - lastVisitTime > EXPIRATION_TIME;

const resetTime = (now) => ({
  lastVisitTime: now,
  timeOnSite: 0,
  isReady: false,
});

const updateTime = (state, now, threshold) => ({
  lastVisitTime: now,
  timeOnSite: Math.min(
    (state.timeOnSite ?? 0) + DELAY,
    threshold
  ),
  isReady: state.isReady ?? false,
});

const tick(state, now, threshold) => {
  const isExpired = hasVisitExpired(state, now);
  const next = isExpired ? resetTime(now) : updateTime(state, now, threshold);
  const shouldNotify = next.timeOnSite >= threshold && !next.isReady;

  return {
    state: {
      ...next,
      isReady: next.isReady || shouldNotify,
    },
    shouldResetMetrika: isExpired,
    shouldNotify,
  };
};

// Работа с изменением состояния
export const getStoredTime = () => storage.get(LS_TIME_ON_SITE, {});

export const isVisitExpired = () => hasVisitExpired(getStoredTime(), Date.now());

export const timer = (threshold, callback) => {
  const intervalId = setInterval(() => {
    if (document.visibilityState !== "visible") return;

    const {
      state,
      shouldResetMetrika,
      shouldNotify,
    } = tick(getStoredTime(), Date.now(), threshold);

    if (shouldResetMetrika) resetMetrikaFlag();

    storage.set(LS_TIME_ON_SITE, state);

    if (shouldNotify) callback();
  }, DELAY);

  return () => clearInterval(intervalId);
};
```

Исходный код
```js
import { storage } from "../utils/storage";
import { resetMetrikaFlag } from "./metrika";

const DELAY = 1000;
const EXPIRATION_TIME = 1800000;
const LS_TIME_ON_SITE = "timeOnSite";

export const getStoredTime = () => storage.get(LS_TIME_ON_SITE, {});
const setStoredTime = (data) => storage.set(LS_TIME_ON_SITE, data);

export const isVisitExpired = () => {
  const { lastVisitTime = 0 } = getStoredTime();
  const now = Date.now();
  return now - lastVisitTime > EXPIRATION_TIME;
};

const resetTime = () => {
  const now = Date.now();
  const resetData = { lastVisitTime: now, timeOnSite: 0, isReady: false };
  setStoredTime(resetData);
  return resetData;
};

const updateTime = (threshold) => {
  const now = Date.now();
  const { timeOnSite = 0, isReady = false } = getStoredTime();
  const expired = isVisitExpired();
  if (expired) {
    resetMetrikaFlag();
    return resetTime();
  }
  const updated = { lastVisitTime: now, timeOnSite: Math.min(timeOnSite + DELAY, threshold), isReady };
  setStoredTime(updated);
  return updated;
};

export function timer(threshold, callback) {
  setInterval(() => {
    if (document.visibilityState !== "visible") return;
    const timeData = updateTime(threshold);
    if (timeData.timeOnSite >= threshold && !timeData.isReady) {
      setStoredTime({ ...timeData, isReady: true });
      callback();
    }
  }, DELAY);
}
```
