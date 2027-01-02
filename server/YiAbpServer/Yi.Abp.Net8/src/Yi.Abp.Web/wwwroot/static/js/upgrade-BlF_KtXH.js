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
import { aR as i, __tla as __tla_0 } from "./index-ppRIOr_2.js";
let p, y, U, h, v, S, d, m, u, D, k, f;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  const l = [
    "Succeeded",
    "Failed",
    "RolledBack"
  ];
  u = function(e) {
    return !!(e && l.includes(e));
  };
  d = function(e, t = "Upgrade") {
    const r = e === "WebDirectory";
    return t === "Rollback" ? r ? [
      {
        key: "Pending",
        title: "\u6821\u9A8C\u5907\u4EFD"
      },
      {
        key: "Deploying",
        title: "\u8FD8\u539F\u6587\u4EF6"
      }
    ] : [
      {
        key: "Pending",
        title: "\u6821\u9A8C\u5907\u4EFD"
      },
      {
        key: "Stopping",
        title: "\u505C\u6B62\u670D\u52A1"
      },
      {
        key: "Deploying",
        title: "\u8FD8\u539F\u6587\u4EF6"
      },
      {
        key: "Starting",
        title: "\u542F\u52A8\u670D\u52A1"
      },
      {
        key: "HealthChecking",
        title: "\u5065\u5EB7\u89C2\u5BDF"
      }
    ] : r ? [
      {
        key: "Pending",
        title: "\u51C6\u5907\u6821\u9A8C"
      },
      {
        key: "BackingUp",
        title: "\u65E5\u671F\u5907\u4EFD"
      },
      {
        key: "Deploying",
        title: "\u76EE\u5F55\u90E8\u7F72"
      }
    ] : [
      {
        key: "Pending",
        title: "\u51C6\u5907\u6821\u9A8C"
      },
      {
        key: "Stopping",
        title: "\u505C\u6B62\u670D\u52A1"
      },
      {
        key: "BackingUp",
        title: "\u65E5\u671F\u5907\u4EFD"
      },
      {
        key: "Deploying",
        title: "\u76EE\u5F55\u90E8\u7F72"
      },
      {
        key: "Starting",
        title: "\u542F\u52A8\u670D\u52A1"
      },
      {
        key: "HealthChecking",
        title: "\u5065\u5EB7\u89C2\u5BDF"
      }
    ];
  };
  p = function(e) {
    return e === "WebDirectory" ? "\u76EE\u5F55\u53D1\u5E03\u6A21\u5F0F\uFF1A\u5DF2\u8DF3\u8FC7\u505C\u670D / \u542F\u670D / \u5065\u5EB7\u89C2\u5BDF" : "";
  };
  k = function(e, t) {
    if (!e || t.length === 0) return 0;
    if (e.status === "Succeeded") return t.length;
    const r = t.findIndex((n) => n.key === e.status);
    if (r >= 0) return r;
    let a = 0;
    for (const n of e.steps || []) {
      const s = (n.stage || "").toLowerCase(), o = t.findIndex((c) => c.key.toLowerCase() === s);
      o > a && (a = o);
    }
    return a;
  };
  y = function(e) {
    return e ? e === "Succeeded" ? "finish" : e === "Failed" || e === "RolledBack" ? "error" : "process" : "process";
  };
  f = (e, t, r) => {
    const a = new FormData();
    return a.append("file", t), i.request("post", `/service-upgrade/${e}/upload-package`, {
      data: a,
      timeout: 6e5,
      onUploadProgress: (n) => {
        r && n.total && n.total > 0 && r(Math.min(100, Math.round(n.loaded * 100 / n.total)));
      }
    }, {
      headers: {
        "Content-Type": "multipart/form-data"
      }
    });
  };
  S = (e) => i.request("get", `/service-upgrade/${e}/backups`);
  U = (e) => i.request("get", "/service-upgrade/logs", {
    params: e
  });
  h = (e) => i.request("get", `/service-upgrade/logs/${e}`);
  D = (e, t) => i.request("post", `/service-upgrade/${e}/execute-async`, {
    data: t
  });
  m = (e, t) => i.request("post", `/service-upgrade/${e}/rollback-async`, {
    data: t
  });
  v = (e) => i.request("get", `/service-upgrade/logs/${e}/progress`);
}));
export {
  __tla,
  p as a,
  y as b,
  U as c,
  h as d,
  v as e,
  S as f,
  d as g,
  m as h,
  u as i,
  D as j,
  k as r,
  f as u
};
