var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e) {
        reject(e);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e) {
        reject(e);
      }
    };
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { aQ as s, __tla as __tla_0 } from "./index-DkIr0kWG.js";
let r, n, m, c, S, g, d, o, u, p, v, i;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  r = [
    "appsettings.json",
    "appsettings.*.json",
    "logs/**",
    "data/**"
  ];
  n = (e) => s.request("get", "/managed-service", {
    params: e
  });
  c = (e) => s.request("post", "/managed-service", {
    data: e
  });
  i = (e, t) => s.request("put", `/managed-service/${e}`, {
    data: t
  });
  g = (e) => s.request("delete", `/managed-service/${e}`);
  o = () => s.request("get", "/managed-service/nssm-info");
  u = (e) => s.request("post", `/managed-service/${e}/install`);
  d = (e) => s.request("post", `/managed-service/${e}/start`);
  v = (e) => s.request("post", `/managed-service/${e}/stop`);
  p = (e) => s.request("post", `/managed-service/${e}/restart`);
  m = (e) => s.request("post", `/managed-service/${e}/uninstall`);
  S = (e) => s.request("post", `/managed-service/${e}/refresh-status`);
}));
export {
  r as D,
  __tla,
  n as a,
  m as b,
  c,
  S as d,
  g as e,
  d as f,
  o as g,
  u as i,
  p as r,
  v as s,
  i as u
};
