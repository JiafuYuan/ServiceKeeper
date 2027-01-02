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
import { aR as s, __tla as __tla_0 } from "./index-D2_i-WLu.js";
let a, n, c, u, i, v, f, g;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  i = (r, e = "") => s.request("get", `/service-config/${r}/entries`, {
    params: e ? {
      subPath: e
    } : void 0
  });
  n = (r = "", e = "directory") => s.request("get", "/service-config/host-fs", {
    params: r ? {
      path: r,
      mode: e
    } : {
      mode: e
    }
  });
  c = (r, e = "") => s.request("get", "/service-config/browse-directory", {
    params: e ? {
      workDirectory: r,
      subPath: e
    } : {
      workDirectory: r
    }
  });
  a = (r, e) => s.request("get", `/service-config/${r}/file`, {
    params: {
      relativePath: e
    }
  });
  f = (r, e) => s.request("put", `/service-config/${r}/file`, {
    data: e
  });
  g = (r, e) => s.request("post", `/service-config/${r}/validate-json`, {
    data: {
      content: e
    }
  });
  u = (r, e, t) => s.request("get", `/service-config/${r}/diff`, {
    params: {
      leftRelativePath: e,
      rightRelativePath: t
    }
  });
  v = (r, e) => s.request("post", `/service-config/${r}/restore-backup`, {
    data: e
  });
}));
export {
  __tla,
  a,
  n as b,
  c,
  u as d,
  i as g,
  v as r,
  f as s,
  g as v
};
