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
import { aR as t, __tla as __tla_0 } from "./index-BB8OL6Yx.js";
let o, c, q, u, S, f, d, g, m, p, h, P, $, M, l, v, i;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  o = [
    "appsettings.json",
    "appsettings.*.json",
    "logs/**",
    "data/**"
  ];
  c = (e) => t.request("get", "/managed-service", {
    params: e
  });
  u = (e) => t.request("post", "/managed-service", {
    data: e
  });
  i = (e, a) => t.request("put", `/managed-service/${e}`, {
    data: a
  });
  d = (e) => t.request("delete", `/managed-service/${e}`);
  g = () => t.request("get", "/managed-service/nssm-info");
  p = (e) => t.request("post", `/managed-service/${e}/install`);
  m = (e) => t.request("post", `/managed-service/${e}/start`);
  v = (e) => t.request("post", `/managed-service/${e}/stop`);
  l = (e) => t.request("post", `/managed-service/${e}/restart`);
  q = (e) => t.request("post", `/managed-service/${e}/uninstall`);
  S = (e) => t.request("post", `/managed-service/${e}/sync-nssm-config`);
  f = (e) => t.request("post", `/managed-service/${e}/refresh-status`);
  M = (e, a) => t.request("put", `/managed-service/${e}/preserve-patterns`, {
    data: {
      preservePatterns: a
    }
  });
  $ = (e) => t.request("get", "/managed-service/detect-startup", {
    params: {
      workDirectory: e
    }
  });
  h = (e, a) => {
    const r = new FormData();
    return r.append("file", e), t.request("post", "/managed-service/upload-bootstrap-package", {
      data: r,
      timeout: 6e5,
      onUploadProgress: (s) => {
        a && s.total && s.total > 0 && a(Math.min(100, Math.round(s.loaded * 100 / s.total)));
      }
    }, {
      headers: {
        "Content-Type": "multipart/form-data"
      }
    });
  };
  P = (e) => t.request("post", "/managed-service/create-from-package", {
    data: e,
    timeout: 6e5
  });
}));
export {
  o as D,
  __tla,
  c as a,
  q as b,
  u as c,
  S as d,
  f as e,
  d as f,
  g,
  m as h,
  p as i,
  h as j,
  P as k,
  $ as l,
  M as m,
  l as r,
  v as s,
  i as u
};
