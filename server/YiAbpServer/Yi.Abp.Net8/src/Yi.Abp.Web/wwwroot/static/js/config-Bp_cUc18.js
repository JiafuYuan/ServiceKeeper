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
import { aR as r, __tla as __tla_0 } from "./index-CgKz9MIP.js";
let a, i, n, o, c, g;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  o = (s, e = "") => r.request("get", `/service-config/${s}/entries`, {
    params: e ? {
      subPath: e
    } : void 0
  });
  i = (s = "", e = "directory") => r.request("get", "/service-config/host-fs", {
    params: s ? {
      path: s,
      mode: e
    } : {
      mode: e
    }
  });
  n = (s, e = "") => r.request("get", "/service-config/browse-directory", {
    params: e ? {
      workDirectory: s,
      subPath: e
    } : {
      workDirectory: s
    }
  });
  a = (s, e) => r.request("get", `/service-config/${s}/file`, {
    params: {
      relativePath: e
    }
  });
  c = (s, e) => r.request("put", `/service-config/${s}/file`, {
    data: e
  });
  g = (s, e) => r.request("post", `/service-config/${s}/validate-json`, {
    data: {
      content: e
    }
  });
}));
export {
  __tla,
  a,
  i as b,
  n as c,
  o as g,
  c as s,
  g as v
};
