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
import { aR as r, __tla as __tla_0 } from "./index-CDYRLFwy.js";
let i, S, p, l, d, g, m, n;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  const c = [
    "Succeeded",
    "Failed",
    "RolledBack"
  ];
  g = function(e) {
    return !!(e && c.includes(e));
  };
  n = (e, a, s) => {
    const o = new FormData();
    return o.append("file", a), r.request("post", `/service-upgrade/${e}/upload-package`, {
      data: o,
      timeout: 6e5,
      onUploadProgress: (t) => {
        s && t.total && t.total > 0 && s(Math.min(100, Math.round(t.loaded * 100 / t.total)));
      }
    }, {
      headers: {
        "Content-Type": "multipart/form-data"
      }
    });
  };
  p = (e) => r.request("get", `/service-upgrade/${e}/backups`);
  d = (e) => r.request("get", "/service-upgrade/logs", {
    params: e
  });
  i = (e) => r.request("get", `/service-upgrade/logs/${e}`);
  l = (e, a) => r.request("post", `/service-upgrade/${e}/execute-async`, {
    data: a
  });
  m = (e, a) => r.request("post", `/service-upgrade/${e}/rollback-async`, {
    data: a
  });
  S = (e) => r.request("get", `/service-upgrade/logs/${e}/progress`);
}));
export {
  __tla,
  i as a,
  S as b,
  p as c,
  l as e,
  d as g,
  g as i,
  m as r,
  n as u
};
