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
import { aR as e, __tla as __tla_0 } from "./index-jC7VGbWw.js";
let n, s, i;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e2) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  s = () => e.request("get", "/service-monitor/overview");
  i = () => e.request("post", "/service-monitor/poll-now");
  n = (o, r = {}) => e.request("get", `/service-monitor/${o}/logs`, {
    params: r
  });
}));
export {
  __tla,
  n as a,
  s as g,
  i as p
};
