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
import { aR as t, __tla as __tla_0 } from "./index-ppRIOr_2.js";
let o, c, S, u, q, i, m, g, $, p, h, f, M, l, v, d;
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
  d = (e, a) => t.request("put", `/managed-service/${e}`, {
    data: a
  });
  i = (e) => t.request("delete", `/managed-service/${e}`);
  g = () => t.request("get", "/managed-service/nssm-info");
  p = (e) => t.request("post", `/managed-service/${e}/install`);
  m = (e) => t.request("post", `/managed-service/${e}/start`);
  v = (e) => t.request("post", `/managed-service/${e}/stop`);
  l = (e) => t.request("post", `/managed-service/${e}/restart`);
  S = (e) => t.request("post", `/managed-service/${e}/uninstall`);
  q = (e) => t.request("post", `/managed-service/${e}/refresh-status`);
  M = (e, a) => t.request("put", `/managed-service/${e}/preserve-patterns`, {
    data: {
      preservePatterns: a
    }
  });
  f = (e) => t.request("get", "/managed-service/detect-startup", {
    params: {
      workDirectory: e
    }
  });
  $ = (e, a) => {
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
  h = (e) => t.request("post", "/managed-service/create-from-package", {
    data: e,
    timeout: 6e5
  });
}));
export {
  o as D,
  __tla,
  c as a,
  S as b,
  u as c,
  q as d,
  i as e,
  m as f,
  g,
  $ as h,
  p as i,
  h as j,
  f as k,
  M as l,
  l as r,
  v as s,
  d as u
};
