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
import { aR as s, __tla as __tla_0 } from "./index-CgKz9MIP.js";
let r, n, m, c, S, u, o, g, q, d, p, v, i;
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
  u = (e) => s.request("delete", `/managed-service/${e}`);
  g = () => s.request("get", "/managed-service/nssm-info");
  d = (e) => s.request("post", `/managed-service/${e}/install`);
  o = (e) => s.request("post", `/managed-service/${e}/start`);
  v = (e) => s.request("post", `/managed-service/${e}/stop`);
  p = (e) => s.request("post", `/managed-service/${e}/restart`);
  m = (e) => s.request("post", `/managed-service/${e}/uninstall`);
  S = (e) => s.request("post", `/managed-service/${e}/refresh-status`);
  q = (e, t) => s.request("put", `/managed-service/${e}/preserve-patterns`, {
    data: {
      preservePatterns: t
    }
  });
}));
export {
  r as D,
  __tla,
  n as a,
  m as b,
  c,
  S as d,
  u as e,
  o as f,
  g,
  q as h,
  d as i,
  p as r,
  v as s,
  i as u
};
