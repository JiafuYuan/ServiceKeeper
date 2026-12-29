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
import { aS as t, __tla as __tla_0 } from "./index-ouWdieYA.js";
let i, g, c, n, d, p;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  p = (e, r, s) => {
    const o = new FormData();
    return o.append("file", r), t.request("post", `/service-upgrade/${e}/upload-package`, {
      data: o,
      timeout: 6e5,
      onUploadProgress: (a) => {
        s && a.total && a.total > 0 && s(Math.min(100, Math.round(a.loaded * 100 / a.total)));
      }
    }, {
      headers: {
        "Content-Type": "multipart/form-data"
      }
    });
  };
  c = (e, r) => t.request("post", `/service-upgrade/${e}/execute`, {
    data: r,
    timeout: 6e5
  });
  g = (e) => t.request("get", `/service-upgrade/${e}/backups`);
  d = (e, r) => t.request("post", `/service-upgrade/${e}/rollback`, {
    data: r,
    timeout: 6e5
  });
  n = (e) => t.request("get", "/service-upgrade/logs", {
    params: e
  });
  i = (e) => t.request("get", `/service-upgrade/logs/${e}`);
}));
export {
  __tla,
  i as a,
  g as b,
  c as e,
  n as g,
  d as r,
  p as u
};
