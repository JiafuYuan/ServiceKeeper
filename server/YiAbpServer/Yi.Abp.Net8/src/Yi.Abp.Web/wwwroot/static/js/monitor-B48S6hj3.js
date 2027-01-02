var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { aR as e, __tla as __tla_0 } from "./index-BcuqSTbG.js";
let m, c, u, i, s, n, a;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e2) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  s = () => e.request("get", "/service-monitor/overview");
  n = () => e.request("post", "/service-monitor/poll-now");
  i = (t, r = {}) => e.request("get", `/service-monitor/${t}/logs`, {
    params: r
  });
  u = (t) => e.request("post", `/service-monitor/${t}/probe-health`);
  c = () => e.request("get", "/service-monitor/retention-summary");
  a = () => e.request("post", "/service-monitor/run-retention-cleanup");
  m = () => e.request("get", "/service-monitor/security-status");
}));
export {
  __tla,
  m as a,
  c as b,
  u as c,
  i as d,
  s as g,
  n as p,
  a as r
};
