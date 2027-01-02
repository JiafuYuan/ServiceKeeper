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
import { aR as e, __tla as __tla_0 } from "./index-D2_i-WLu.js";
let a, u, i, n, s, c;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e2) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  n = () => e.request("get", "/service-monitor/overview");
  s = () => e.request("post", "/service-monitor/poll-now");
  i = (t, r = {}) => e.request("get", `/service-monitor/${t}/logs`, {
    params: r
  });
  u = (t) => e.request("post", `/service-monitor/${t}/probe-health`);
  a = () => e.request("get", "/service-monitor/retention-summary");
  c = () => e.request("post", "/service-monitor/run-retention-cleanup");
}));
export {
  __tla,
  a,
  u as b,
  i as c,
  n as g,
  s as p,
  c as r
};
