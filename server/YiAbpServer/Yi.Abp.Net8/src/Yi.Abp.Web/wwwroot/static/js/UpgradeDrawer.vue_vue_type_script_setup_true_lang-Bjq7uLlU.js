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
import { d as Be, v as P, q as _, J as Te, L as Ve, aO as $e, r as c, o as n, h as g, i as r, c as v, b as i, f as s, U as d, g as o, V as p, Q as L, R as O, aA as $, aP as ze, __tla as __tla_0 } from "./index-CDYRLFwy.js";
import { _ as Fe, __tla as __tla_1 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-D8pxWWky.js";
import { l as Re, __tla as __tla_2 } from "./service-X13EO_ZV.js";
import { u as Le, e as Ne, b as Ue, __tla as __tla_3 } from "./upgrade-2cQjhmB7.js";
let Rt;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_2;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_3;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let Me, De, Ie, Ee, Ae, Oe, je, He, We, qe, Ze, Ge, Je, Ke, Qe, Xe, Ye, et, tt, lt, at, st, nt, rt, it, ot, ut, dt, ct, vt, pt, mt, ft, _t, gt, yt, bt, ht, kt, xt, wt, St, Pt, Ct, Bt, Tt;
  Me = {
    key: 0,
    class: "flex flex-col gap-4"
  };
  De = {
    class: "font-mono font-medium"
  };
  Ie = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3"
  };
  Ee = {
    class: "flex items-center justify-between gap-2 mb-2"
  };
  Ae = s("div", {
    class: "text-xs font-medium text-gray-600 dark:text-gray-300"
  }, [
    o(" \u5F53\u524D\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355\uFF08\u4E0D\u8986\u76D6\u3001\u4E0D\u5220\u9664\u7EBF\u4E0A\u72EC\u6709\u6587\u4EF6\u5982 "),
    s("code", null, ".pfx"),
    o("\uFF0C\u65B0\u5305\u540C\u540D\u6587\u4EF6\u53E6\u5B58\u4E3A "),
    s("code", null, ".new"),
    o("\uFF09 ")
  ], -1);
  Oe = {
    class: "flex flex-wrap gap-1.5"
  };
  je = {
    key: 0,
    class: "text-xs text-gray-400"
  };
  He = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  We = s("div", {
    class: "text-sm font-medium"
  }, "1. \u4E0A\u4F20 .zip \u5347\u7EA7\u5305\u5E76\u6267\u884C\u5B89\u5168\u9884\u68C0", -1);
  qe = s("div", {
    class: "py-2"
  }, [
    s("div", {
      class: "text-sm text-gray-600 dark:text-gray-300"
    }, [
      o(" \u5C06 "),
      s("strong", null, ".zip"),
      o(" \u5347\u7EA7\u5305\u62D6\u62FD\u5230\u6B64\u5904\uFF0C\u6216 "),
      s("span", {
        class: "text-blue-500"
      }, "\u70B9\u51FB\u9009\u62E9\u6587\u4EF6")
    ]),
    s("div", {
      class: "text-xs text-gray-400 mt-1"
    }, " \u670D\u52A1\u7AEF\u5B9E\u65F6\u6267\u884C ZipSlip / ZipBomb / \u7B26\u53F7\u94FE\u63A5 / \u5927\u5C0F\u5199\u51B2\u7A81\u5B89\u5168\u9884\u68C0\u5E76\u8BA1\u7B97 SHA256 ")
  ], -1);
  Ze = {
    key: 2,
    class: "bg-green-50 dark:bg-green-900/20 border border-green-200 dark:border-green-800 rounded p-3 text-xs flex flex-col gap-1.5"
  };
  Ge = {
    class: "flex items-center justify-between gap-2"
  };
  Je = {
    class: "font-medium text-green-700 dark:text-green-300"
  };
  Ke = {
    class: "text-gray-600 dark:text-gray-300 break-all"
  };
  Qe = {
    class: "font-mono"
  };
  Xe = {
    class: "flex flex-wrap items-center gap-1 mt-0.5"
  };
  Ye = s("span", {
    class: "text-gray-500"
  }, "\u9876\u5C42\u6761\u76EE\u9884\u89C8\uFF1A", -1);
  et = {
    key: 0,
    class: "text-gray-400"
  };
  tt = {
    key: 0,
    class: "text-amber-600 dark:text-amber-400 mt-0.5"
  };
  lt = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  at = s("div", {
    class: "text-sm font-medium"
  }, "2. \u914D\u7F6E\u5347\u7EA7\u53C2\u6570", -1);
  st = {
    class: "text-xs text-gray-400 mt-1 w-full"
  };
  nt = s("span", {
    class: "text-xs text-gray-400 ml-2"
  }, " \u4EC5\u5F53\u5305\u5185\u5168\u90E8\u5185\u5BB9\u4F4D\u4E8E\u552F\u4E00\u9876\u5C42\u6587\u4EF6\u5939\u4E0B\u65F6\u5265\u79BB\u8BE5\u5C42 ", -1);
  rt = s("span", {
    class: "text-xs text-gray-400 ml-2"
  }, " \u542F\u52A8\u5931\u8D25\u6216\u5065\u5EB7\u89C2\u5BDF\u671F\u5D29\u6E83\u65F6\u81EA\u52A8\u4F7F\u7528\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u6062\u590D ", -1);
  it = {
    class: "flex items-center justify-between gap-2"
  };
  ot = {
    key: 0,
    class: "text-xs text-blue-500"
  };
  ut = {
    key: 1
  };
  dt = {
    key: 0,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  ct = {
    class: "flex flex-wrap items-center justify-between gap-2"
  };
  vt = s("div", {
    class: "text-sm font-medium"
  }, "3. \u5B9E\u65F6\u6267\u884C\u8FDB\u5EA6\u4E0E\u7ED3\u679C", -1);
  pt = {
    class: "flex flex-wrap items-center gap-2"
  };
  mt = {
    class: "text-xs text-gray-500"
  };
  ft = {
    key: 1,
    class: "flex items-center justify-between gap-2 px-3 py-2 rounded bg-amber-50 dark:bg-amber-900/20 border border-amber-200 dark:border-amber-800 text-xs"
  };
  _t = s("span", {
    class: "text-amber-700 dark:text-amber-300"
  }, [
    o(" \u68C0\u6D4B\u5230\u4FDD\u7559\u914D\u7F6E\u6587\u4EF6\u5DF2\u53E6\u5B58\u65B0\u7248\u53C2\u8003\uFF08"),
    s("code", null, ".new"),
    o("\uFF09\uFF0C\u5EFA\u8BAE\u5BF9\u6BD4\u5E76\u6309\u9700\u5408\u5E76\u65B0\u914D\u7F6E\u9879\u3002 ")
  ], -1);
  gt = {
    key: 2,
    class: "text-xs text-gray-500 break-all"
  };
  yt = {
    class: "font-mono"
  };
  bt = s("div", {
    class: "text-xs font-medium text-gray-500 mb-2"
  }, "\u9636\u6BB5\u6B65\u9AA4\u65F6\u95F4\u8F74", -1);
  ht = {
    class: "text-xs font-medium"
  };
  kt = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  xt = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  wt = {
    key: 3
  };
  St = {
    class: "text-xs font-medium text-gray-500 mb-2"
  };
  Pt = {
    key: 0,
    class: "flex items-center justify-between gap-2"
  };
  Ct = {
    class: "font-mono text-xs truncate"
  };
  Bt = {
    key: 1,
    class: "text-gray-400"
  };
  Tt = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  Rt = Be({
    __name: "UpgradeDrawer",
    props: {
      visible: {
        type: Boolean
      },
      service: {}
    },
    emits: [
      "update:visible",
      "completed",
      "preserve-updated",
      "open-config-diff"
    ],
    setup(ne, { emit: re }) {
      const f = ne, N = re, J = P({
        get: () => f.visible,
        set: (e) => N("update:visible", e)
      }), j = _(false), H = _(false), z = _([]), C = _(false), x = _(0), w = _(""), m = _(null), B = _(""), F = _(false), R = _(true), T = _(false), S = P(() => {
        var _a;
        return ((_a = f.service) == null ? void 0 : _a.deployMode) === "WebDirectory";
      }), U = _(false), h = _(""), K = _(""), l = _(null), W = _(false);
      let M = null, D = false;
      const b = P(() => U.value || l.value !== null && !l.value.isTerminal), ie = P(() => [
        {
          key: "Pending",
          title: "\u51C6\u5907\u6821\u9A8C"
        },
        {
          key: "Stopping",
          title: S.value ? "\u505C\u670D(\u8DF3\u8FC7)" : "\u505C\u6B62\u670D\u52A1"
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
          title: S.value ? "\u542F\u52A8(\u8DF3\u8FC7)" : "\u542F\u52A8\u670D\u52A1"
        },
        {
          key: "HealthChecking",
          title: S.value ? "\u5065\u5EB7\u68C0\u67E5(\u8DF3\u8FC7)" : "\u5065\u5EB7\u89C2\u5BDF"
        }
      ]), oe = P(() => l.value ? l.value.status === "Succeeded" ? 6 : Math.max(0, Math.min(5, l.value.currentStageIndex)) : 0), ue = P(() => {
        var _a;
        const e = (_a = l.value) == null ? void 0 : _a.status;
        return e ? e === "Succeeded" ? "finish" : e === "Failed" || e === "RolledBack" ? "error" : "process" : "process";
      }), Q = P(() => {
        var _a, _b;
        return ((_b = (((_a = l.value) == null ? void 0 : _a.skippedFiles) || []).find((u) => !!u.newFileRelativePath)) == null ? void 0 : _b.relativePath) || "";
      }), X = {
        Pending: {
          label: "\u51C6\u5907\u4E2D",
          type: "info"
        },
        Stopping: {
          label: "\u505C\u670D\u4E2D",
          type: "warning"
        },
        BackingUp: {
          label: "\u5907\u4EFD\u4E2D",
          type: "primary"
        },
        Deploying: {
          label: "\u90E8\u7F72\u4E2D",
          type: "primary"
        },
        Starting: {
          label: "\u542F\u52A8\u4E2D",
          type: "primary"
        },
        HealthChecking: {
          label: "\u5065\u5EB7\u68C0\u67E5\u4E2D",
          type: "primary"
        },
        Succeeded: {
          label: "\u5347\u7EA7\u6210\u529F",
          type: "success"
        },
        Failed: {
          label: "\u5347\u7EA7\u5931\u8D25",
          type: "danger"
        },
        RolledBack: {
          label: "\u5DF2\u81EA\u52A8\u56DE\u6EDA",
          type: "warning"
        }
      };
      function de(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function q(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function I(e, t) {
        var _a, _b, _c, _d, _e;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e.message) || (e == null ? void 0 : e.message) || t;
      }
      function Y(e) {
        return e === "PreservedAndSavedAsNew" ? {
          label: "\u4FDD\u7559\u73B0\u7F51\u5E76\u53E6\u5B58 .new",
          type: "warning"
        } : e === "PreservedSkipped" ? {
          label: "\u8DF3\u8FC7\u4FDD\u62A4\u73B0\u7F51",
          type: "info"
        } : e === "CreatedMissingPreserved" ? {
          label: "\u73B0\u7F51\u7F3A\u5931\u5DF2\u8865\u5EFA",
          type: "success"
        } : {
          label: e,
          type: "primary"
        };
      }
      function V() {
        M !== null && (clearInterval(M), M = null), W.value = false, D = false;
      }
      function ee(e) {
        return __async(this, null, function* () {
          if (!(D || !e)) {
            D = true;
            try {
              const u = (yield Ue(e)).data;
              l.value = u, u.isTerminal && (V(), u.status === "Succeeded" ? $(`\u670D\u52A1\u300C${u.serviceName}\u300D\u5347\u7EA7\u6210\u529F`, {
                type: "success"
              }) : u.status === "RolledBack" ? $("\u5347\u7EA7\u5065\u5EB7\u68C0\u67E5\u672A\u901A\u8FC7\uFF0C\u5DF2\u81EA\u52A8\u56DE\u6EDA\u5E76\u6062\u590D\u65E7\u7248\u672C\u8FD0\u884C", {
                type: "warning"
              }) : $(u.errorMessage || "\u5347\u7EA7\u6267\u884C\u5931\u8D25\uFF0C\u8BF7\u67E5\u770B\u6B65\u9AA4\u660E\u7EC6", {
                type: "error"
              }), N("completed", u));
            } catch (t) {
              h.value = I(t, "\u8F6E\u8BE2\u5347\u7EA7\u8FDB\u5EA6\u5931\u8D25");
            } finally {
              D = false;
            }
          }
        });
      }
      function ce(e) {
        V(), K.value = e, W.value = true, ee(e), M = setInterval(() => {
          ee(e);
        }, 1e3);
      }
      function ve() {
        var _a, _b, _c;
        V(), C.value = false, x.value = 0, w.value = "", m.value = null, B.value = "", F.value = false, R.value = (_b = (_a = f.service) == null ? void 0 : _a.autoRollbackOnFail) != null ? _b : true, T.value = false, U.value = false, h.value = "", K.value = "", l.value = null, z.value = [
          ...((_c = f.service) == null ? void 0 : _c.preservePatterns) || []
        ];
      }
      function pe(e) {
        return __async(this, null, function* () {
          if (f.service) {
            H.value = true;
            try {
              const t = yield Re(f.service.id, e);
              z.value = t.data.preservePatterns || [], $("\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355\u5DF2\u66F4\u65B0\uFF0C\u672C\u6B21\u5347\u7EA7\u5C06\u7ACB\u5373\u751F\u6548", {
                type: "success"
              }), N("preserve-updated");
            } catch (t) {
              $(I(t, "\u66F4\u65B0\u4FDD\u7559\u767D\u540D\u5355\u5931\u8D25"), {
                type: "error"
              });
            } finally {
              H.value = false;
            }
          }
        });
      }
      function me(e) {
        return __async(this, null, function* () {
          if (!f.service) return;
          const t = e.file;
          if (!t.name.toLowerCase().endsWith(".zip")) {
            w.value = "\u4EC5\u652F\u6301\u4E0A\u4F20 .zip \u683C\u5F0F\u7684\u5347\u7EA7\u5305\u6587\u4EF6\u3002";
            return;
          }
          C.value = true, x.value = 0, w.value = "", m.value = null, l.value = null, h.value = "";
          try {
            const u = yield Le(f.service.id, t, (k) => {
              x.value = k;
            });
            m.value = u.data, x.value = 100, F.value = u.data.suggestedStripTopLevel, $("\u5347\u7EA7\u5305\u4E0A\u4F20\u4E0E\u5B89\u5168\u9884\u68C0\u901A\u8FC7", {
              type: "success"
            });
          } catch (u) {
            w.value = I(u, "\u5347\u7EA7\u5305\u4E0A\u4F20\u6216\u5B89\u5168\u9884\u68C0\u5931\u8D25"), m.value = null;
          } finally {
            C.value = false;
          }
        });
      }
      function fe() {
        return __async(this, null, function* () {
          var _a;
          if (!f.service || !m.value) return;
          const e = B.value.trim() ? `\u76EE\u6807\u7248\u672C\uFF1A${B.value.trim()}\uFF0C` : "", t = T.value ? "\u3010\u589E\u91CF\u8986\u76D6\uFF1A\u4E0D\u5220\u9664\u8001\u76EE\u5F55\u5176\u4ED6\u6587\u4EF6\u3011" : "\u3010\u955C\u50CF\u66FF\u6362\uFF1A\u53D7\u767D\u540D\u5355\u4FDD\u62A4\u3011", u = S.value ? `\u5C06\u4F9D\u6B21\u6267\u884C\u65E5\u671F\u5907\u4EFD\u4E0E\u76EE\u5F55\u6587\u4EF6\u66FF\u6362${t}\uFF08\u7EAF\u76EE\u5F55\u53D1\u5E03\uFF0C\u8DF3\u8FC7\u505C\u670D/\u542F\u670D\uFF09\u3002` : `\u5C06\u4F9D\u6B21\u6267\u884C\u505C\u670D\u3001\u65E5\u671F\u5907\u4EFD\u3001\u76EE\u5F55\u6587\u4EF6\u90E8\u7F72${t}\u3001\u542F\u52A8\u4E0E\u5065\u5EB7\u89C2\u5BDF\u3002`, k = R.value ? "\u5931\u8D25\u65F6\u5C06\u81EA\u52A8\u56DE\u6EDA\u81F3\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u3002" : "\u5DF2\u5173\u95ED\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA\uFF0C\u8BF7\u6CE8\u610F\u98CE\u9669\u3002";
          try {
            yield ze.confirm(`\u786E\u5B9A\u5BF9\u300C${f.service.serviceName}\u300D\u6267\u884C\u5B89\u5168\u53D1\u5E03\u5417\uFF1F${e}${u}${k}`, "\u786E\u8BA4\u5F00\u59CB\u5B89\u5168\u53D1\u5E03", {
              confirmButtonText: "\u786E\u8BA4\u5F00\u59CB\u53D1\u5E03",
              cancelButtonText: "\u53D6\u6D88",
              type: "warning"
            });
          } catch (e2) {
            return;
          }
          U.value = true, h.value = "", l.value = null;
          try {
            const y = (yield Ne(f.service.id, {
              packageToken: m.value.packageToken,
              targetVersion: B.value.trim() || void 0,
              stripTopLevelDirectory: F.value,
              autoRollbackOnFail: R.value,
              incrementalOverlay: T.value
            })).data;
            l.value = {
              upgradeLogId: y.upgradeLogId,
              serviceId: y.serviceId,
              serviceName: y.serviceName,
              operationType: y.operationType,
              status: y.status,
              isTerminal: false,
              currentStageIndex: 0,
              totalStages: 6,
              healthCheckSeconds: S.value ? 0 : (_a = f.service.healthCheckSeconds) != null ? _a : 15,
              healthCheckRemainingSeconds: null,
              autoRolledBack: false,
              durationMs: 0,
              startedAt: y.startedAt,
              steps: [],
              skippedFiles: []
            }, ce(y.upgradeLogId);
          } catch (E) {
            h.value = I(E, "\u63D0\u4EA4\u5F02\u6B65\u5347\u7EA7\u4EFB\u52A1\u5931\u8D25");
          } finally {
            U.value = false;
          }
        });
      }
      function te(e) {
        if (!f.service) return;
        const t = e || Q.value;
        t && N("open-config-diff", {
          serviceId: f.service.id,
          relativePath: t
        });
      }
      return Te(() => {
        var _a;
        return [
          f.visible,
          (_a = f.service) == null ? void 0 : _a.id
        ];
      }, ([e, t]) => {
        if (!e) {
          V();
          return;
        }
        e && t && ve();
      }), Ve(() => {
        V();
      }), $e(() => {
        V();
      }), (e, t) => {
        var _a, _b;
        const u = c("el-tag"), k = c("el-descriptions-item"), E = c("el-descriptions"), y = c("el-button"), _e = c("el-upload"), ge = c("el-progress"), Z = c("el-alert"), ye = c("el-input"), A = c("el-form-item"), le = c("el-radio-button"), be = c("el-radio-group"), ae = c("el-switch"), he = c("el-form"), ke = c("el-step"), xe = c("el-steps"), we = c("el-timeline-item"), Se = c("el-timeline"), G = c("el-table-column"), Pe = c("el-table"), Ce = c("el-drawer");
        return n(), g(Ce, {
          modelValue: J.value,
          "onUpdate:modelValue": t[9] || (t[9] = (a) => J.value = a),
          title: `\u5B89\u5168\u5347\u7EA7 \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "760px",
          "destroy-on-close": ""
        }, {
          default: r(() => {
            var _a2, _b2;
            return [
              e.service ? (n(), v("div", Me, [
                i(E, {
                  column: 2,
                  border: "",
                  size: "small"
                }, {
                  default: r(() => [
                    i(k, {
                      label: "\u670D\u52A1/\u9879\u76EE\u540D"
                    }, {
                      default: r(() => [
                        s("span", De, d(e.service.serviceName), 1),
                        S.value ? (n(), g(u, {
                          key: 0,
                          size: "small",
                          type: "primary",
                          effect: "light",
                          class: "ml-2"
                        }, {
                          default: r(() => [
                            o(" Web / \u76EE\u5F55\u53D1\u5E03 ")
                          ]),
                          _: 1
                        })) : p("", true)
                      ]),
                      _: 1
                    }),
                    i(k, {
                      label: "\u5F53\u524D\u7248\u672C"
                    }, {
                      default: r(() => [
                        o(d(e.service.currentVersion || "-"), 1)
                      ]),
                      _: 1
                    }),
                    S.value ? p("", true) : (n(), v(L, {
                      key: 0
                    }, [
                      i(k, {
                        label: "\u505C\u670D\u8D85\u65F6"
                      }, {
                        default: r(() => {
                          var _a3;
                          return [
                            o(d((_a3 = e.service.stopTimeoutSeconds) != null ? _a3 : 30) + " \u79D2 ", 1)
                          ];
                        }),
                        _: 1
                      }),
                      i(k, {
                        label: "\u5065\u5EB7\u89C2\u5BDF\u7A97\u53E3"
                      }, {
                        default: r(() => {
                          var _a3;
                          return [
                            o(d((_a3 = e.service.healthCheckSeconds) != null ? _a3 : 15) + " \u79D2 ", 1)
                          ];
                        }),
                        _: 1
                      })
                    ], 64))
                  ]),
                  _: 1
                }),
                s("div", Ie, [
                  s("div", Ee, [
                    Ae,
                    i(y, {
                      size: "small",
                      type: "primary",
                      plain: "",
                      loading: H.value,
                      disabled: b.value,
                      onClick: t[0] || (t[0] = (a) => j.value = true)
                    }, {
                      default: r(() => [
                        o(" \u4ECE\u8001\u76EE\u5F55\u9009\u62E9 ")
                      ]),
                      _: 1
                    }, 8, [
                      "loading",
                      "disabled"
                    ])
                  ]),
                  s("div", Oe, [
                    (n(true), v(L, null, O(z.value, (a) => (n(), g(u, {
                      key: a,
                      size: "small",
                      type: "success",
                      effect: "light"
                    }, {
                      default: r(() => [
                        o(d(a), 1)
                      ]),
                      _: 2
                    }, 1024))), 128)),
                    z.value.length === 0 ? (n(), v("span", je, " \u6682\u672A\u914D\u7F6E\u4FDD\u7559\u767D\u540D\u5355\uFF08\u70B9\u51FB\u53F3\u4FA7\u300C\u4ECE\u8001\u76EE\u5F55\u9009\u62E9\u300D\u52FE\u9009\u9700\u4FDD\u62A4\u7684\u76EE\u5F55\u4E0E\u6587\u4EF6\uFF09 ")) : p("", true)
                  ])
                ]),
                i(Fe, {
                  visible: j.value,
                  "onUpdate:visible": t[1] || (t[1] = (a) => j.value = a),
                  "service-id": e.service.id,
                  "model-value": z.value,
                  title: "\u4ECE\u8001\u7A0B\u5E8F\u76EE\u5F55\u9009\u62E9\u4E0D\u66FF\u6362 / \u4E0D\u5220\u9664\u7684\u76EE\u5F55\u548C\u6587\u4EF6",
                  onConfirm: pe
                }, null, 8, [
                  "visible",
                  "service-id",
                  "model-value"
                ]),
                s("div", He, [
                  We,
                  i(_e, {
                    drag: "",
                    action: "",
                    accept: ".zip",
                    "show-file-list": false,
                    disabled: C.value || b.value,
                    "http-request": me
                  }, {
                    default: r(() => [
                      qe
                    ]),
                    _: 1
                  }, 8, [
                    "disabled"
                  ]),
                  C.value || x.value > 0 && x.value < 100 ? (n(), g(ge, {
                    key: 0,
                    percentage: x.value,
                    "stroke-width": 8
                  }, null, 8, [
                    "percentage"
                  ])) : p("", true),
                  w.value ? (n(), g(Z, {
                    key: 1,
                    type: "error",
                    "show-icon": "",
                    title: w.value,
                    onClose: t[2] || (t[2] = (a) => w.value = "")
                  }, null, 8, [
                    "title"
                  ])) : p("", true),
                  m.value ? (n(), v("div", Ze, [
                    s("div", Ge, [
                      s("span", Je, " \u9884\u68C0\u901A\u8FC7\uFF1A" + d(m.value.fileName), 1),
                      i(u, {
                        size: "small",
                        type: "success"
                      }, {
                        default: r(() => [
                          o(d(de(m.value.sizeBytes)) + " \xB7 " + d(m.value.entryCount) + " \u6761\u76EE ", 1)
                        ]),
                        _: 1
                      })
                    ]),
                    s("div", Ke, [
                      o(" SHA256\uFF1A"),
                      s("code", Qe, d(m.value.sha256), 1)
                    ]),
                    s("div", Xe, [
                      Ye,
                      (n(true), v(L, null, O(m.value.topLevelEntries.slice(0, 12), (a) => (n(), g(u, {
                        key: a,
                        size: "small",
                        effect: "plain"
                      }, {
                        default: r(() => [
                          o(d(a), 1)
                        ]),
                        _: 2
                      }, 1024))), 128)),
                      m.value.topLevelEntries.length > 12 ? (n(), v("span", et, " \u7B49\u5171 " + d(m.value.topLevelEntries.length) + " \u9879 ", 1)) : p("", true)
                    ]),
                    m.value.suggestedStripTopLevel ? (n(), v("div", tt, " \u63D0\u793A\uFF1A\u68C0\u6D4B\u5230\u538B\u7F29\u5305\u6240\u6709\u6587\u4EF6\u5305\u88F9\u5728\u5355\u4E00\u9876\u5C42\u76EE\u5F55\u300C" + d(m.value.topLevelEntries[0]) + "\u300D\u4E0B\uFF0C\u5DF2\u81EA\u52A8\u5EFA\u8BAE\u5F00\u542F\u9876\u5C42\u76EE\u5F55\u5265\u79BB\u3002 ", 1)) : p("", true)
                  ])) : p("", true)
                ]),
                s("div", lt, [
                  at,
                  i(he, {
                    "label-width": "140px",
                    size: "small"
                  }, {
                    default: r(() => [
                      i(A, {
                        label: "\u76EE\u6807\u7248\u672C\u53F7"
                      }, {
                        default: r(() => [
                          i(ye, {
                            modelValue: B.value,
                            "onUpdate:modelValue": t[3] || (t[3] = (a) => B.value = a),
                            placeholder: "\u4F8B\u5982 v2.1.0\uFF08\u53EF\u9009\uFF0C\u5347\u7EA7\u6210\u529F\u540E\u66F4\u65B0\u670D\u52A1\u5F53\u524D\u7248\u672C\uFF09",
                            maxlength: "64",
                            clearable: "",
                            disabled: b.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ])
                        ]),
                        _: 1
                      }),
                      i(A, {
                        label: "\u6587\u4EF6\u66FF\u6362\u65B9\u5F0F"
                      }, {
                        default: r(() => [
                          i(be, {
                            modelValue: T.value,
                            "onUpdate:modelValue": t[4] || (t[4] = (a) => T.value = a),
                            disabled: b.value
                          }, {
                            default: r(() => [
                              i(le, {
                                value: false
                              }, {
                                default: r(() => [
                                  o("\u955C\u50CF\u66FF\u6362\uFF08\u63A8\u8350\uFF09")
                                ]),
                                _: 1
                              }),
                              i(le, {
                                value: true
                              }, {
                                default: r(() => [
                                  o("\u4EC5\u589E\u91CF\u8986\u76D6")
                                ]),
                                _: 1
                              })
                            ]),
                            _: 1
                          }, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          s("div", st, d(T.value ? "\u53EA\u8986\u76D6/\u65B0\u589E\u538B\u7F29\u5305\u5185\u7684\u6587\u4EF6\uFF0C\u7EDD\u4E0D\u5220\u9664\u8001\u76EE\u5F55\u4E2D\u7684\u5176\u4ED6\u6587\u4EF6\uFF08\u9002\u5408\u5C40\u90E8\u8865\u4E01/\u589E\u91CF\u66F4\u65B0\uFF09" : "\u6309\u65B0\u5305\u5B8C\u6574\u540C\u6B65\u76EE\u5F55\uFF0C\u6E05\u7406\u65E7\u6587\u4EF6\u4F46\u4E25\u683C\u4FDD\u62A4\u4E0A\u65B9\u4FDD\u7559\u767D\u540D\u5355\u4E2D\u7684\u76EE\u5F55\u4E0E\u6587\u4EF6"), 1)
                        ]),
                        _: 1
                      }),
                      i(A, {
                        label: "\u5265\u79BB\u5355\u5C42\u9876\u5C42\u76EE\u5F55"
                      }, {
                        default: r(() => [
                          i(ae, {
                            modelValue: F.value,
                            "onUpdate:modelValue": t[5] || (t[5] = (a) => F.value = a),
                            disabled: b.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          nt
                        ]),
                        _: 1
                      }),
                      i(A, {
                        label: "\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA"
                      }, {
                        default: r(() => [
                          i(ae, {
                            modelValue: R.value,
                            "onUpdate:modelValue": t[6] || (t[6] = (a) => R.value = a),
                            disabled: b.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          rt
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  s("div", it, [
                    W.value ? (n(), v("span", ot, " \u540E\u53F0\u4EFB\u52A1\u6267\u884C\u4E2D\uFF08\u6BCF\u79D2\u81EA\u52A8\u5237\u65B0\u8FDB\u5EA6\uFF0C\u5173\u95ED\u62BD\u5C49\u4E0D\u4F1A\u4E2D\u65AD\u5347\u7EA7\uFF09 ")) : (n(), v("span", ut)),
                    i(y, {
                      type: "primary",
                      loading: b.value,
                      disabled: !m.value || C.value || b.value,
                      onClick: fe
                    }, {
                      default: r(() => [
                        o(d(b.value ? "\u5347\u7EA7\u6267\u884C\u4E2D..." : "\u5F00\u59CB\u5B89\u5168\u5347\u7EA7"), 1)
                      ]),
                      _: 1
                    }, 8, [
                      "loading",
                      "disabled"
                    ])
                  ]),
                  h.value ? (n(), g(Z, {
                    key: 0,
                    type: "error",
                    "show-icon": "",
                    title: h.value,
                    onClose: t[7] || (t[7] = (a) => h.value = "")
                  }, null, 8, [
                    "title"
                  ])) : p("", true)
                ]),
                l.value ? (n(), v("div", dt, [
                  s("div", ct, [
                    vt,
                    s("div", pt, [
                      i(u, {
                        type: (_b2 = (_a2 = X[l.value.status]) == null ? void 0 : _a2.type) != null ? _b2 : "info",
                        size: "small"
                      }, {
                        default: r(() => {
                          var _a3, _b3;
                          return [
                            o(d((_b3 = (_a3 = X[l.value.status]) == null ? void 0 : _a3.label) != null ? _b3 : l.value.status), 1)
                          ];
                        }),
                        _: 1
                      }, 8, [
                        "type"
                      ]),
                      l.value.status === "HealthChecking" && l.value.healthCheckRemainingSeconds != null ? (n(), g(u, {
                        key: 0,
                        type: "warning",
                        effect: "dark",
                        size: "small"
                      }, {
                        default: r(() => [
                          o(" \u5065\u5EB7\u89C2\u5BDF\u5012\u8BA1\u65F6\uFF1A" + d(l.value.healthCheckRemainingSeconds) + "s / " + d(l.value.healthCheckSeconds) + "s ", 1)
                        ]),
                        _: 1
                      })) : p("", true),
                      l.value.autoRolledBack ? (n(), g(u, {
                        key: 1,
                        size: "small",
                        type: "warning"
                      }, {
                        default: r(() => [
                          o(" \u5DF2\u89E6\u53D1\u81EA\u52A8\u56DE\u6EDA ")
                        ]),
                        _: 1
                      })) : p("", true),
                      s("span", mt, " \u8017\u65F6 " + d(q(l.value.durationMs)), 1)
                    ])
                  ]),
                  i(xe, {
                    active: oe.value,
                    "process-status": ue.value,
                    "finish-status": "success",
                    "align-center": "",
                    simple: ""
                  }, {
                    default: r(() => [
                      (n(true), v(L, null, O(ie.value, (a) => (n(), g(ke, {
                        key: a.key,
                        title: a.title
                      }, null, 8, [
                        "title"
                      ]))), 128))
                    ]),
                    _: 1
                  }, 8, [
                    "active",
                    "process-status"
                  ]),
                  l.value.isTerminal ? (n(), g(Z, {
                    key: 0,
                    type: l.value.status === "Succeeded" ? "success" : l.value.autoRolledBack ? "warning" : "error",
                    "show-icon": "",
                    closable: false,
                    title: l.value.status === "Succeeded" ? `\u5347\u7EA7\u5DF2\u5B8C\u6210\uFF08\u603B\u8017\u65F6 ${q(l.value.durationMs)}\uFF09` : l.value.autoRolledBack ? "\u5347\u7EA7\u672A\u901A\u8FC7\u5065\u5EB7\u68C0\u67E5\uFF0C\u5DF2\u81EA\u52A8\u56DE\u6EDA\u81F3\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u5E76\u6062\u590D\u8FD0\u884C" : "\u5347\u7EA7\u6267\u884C\u5931\u8D25",
                    description: l.value.errorMessage || void 0
                  }, null, 8, [
                    "type",
                    "title",
                    "description"
                  ])) : p("", true),
                  l.value.isTerminal && Q.value ? (n(), v("div", ft, [
                    _t,
                    i(y, {
                      type: "warning",
                      size: "small",
                      onClick: t[8] || (t[8] = (a) => te())
                    }, {
                      default: r(() => [
                        o(" \u524D\u5F80\u914D\u7F6E\u5BF9\u6BD4 .new ")
                      ]),
                      _: 1
                    })
                  ])) : p("", true),
                  l.value.backupPath ? (n(), v("div", gt, [
                    o(" \u672C\u6B21\u65E5\u671F\u5907\u4EFD\u76EE\u5F55\uFF1A"),
                    s("code", yt, d(l.value.backupPath), 1)
                  ])) : p("", true),
                  s("div", null, [
                    bt,
                    l.value.steps.length > 0 ? (n(), g(Se, {
                      key: 0
                    }, {
                      default: r(() => [
                        (n(true), v(L, null, O(l.value.steps, (a, se) => (n(), g(we, {
                          key: se,
                          type: a.isCompleted === false ? "primary" : a.isSuccess ? "success" : "danger",
                          timestamp: `${a.startedAt} \xB7 ${q(a.durationMs)}`
                        }, {
                          default: r(() => [
                            s("div", ht, [
                              s("span", null, d(a.stepName), 1),
                              i(u, {
                                size: "small",
                                effect: "plain",
                                class: "ml-1.5"
                              }, {
                                default: r(() => [
                                  o(d(a.stage), 1)
                                ]),
                                _: 2
                              }, 1024),
                              a.isCompleted === false ? (n(), g(u, {
                                key: 0,
                                size: "small",
                                type: "primary",
                                effect: "light",
                                class: "ml-1.5"
                              }, {
                                default: r(() => [
                                  o(" \u6267\u884C\u4E2D ")
                                ]),
                                _: 1
                              })) : p("", true)
                            ]),
                            s("div", kt, d(a.message), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type",
                          "timestamp"
                        ]))), 128))
                      ]),
                      _: 1
                    })) : (n(), v("div", xt, "\u6B63\u5728\u7B49\u5F85\u540E\u53F0\u6267\u884C\u5668\u5199\u5165\u9996\u6761\u6B65\u9AA4..."))
                  ]),
                  l.value.isTerminal || l.value.skippedFiles.length > 0 ? (n(), v("div", wt, [
                    s("div", St, " \u4FDD\u7559\u767D\u540D\u5355\u8DF3\u8FC7\u4E0E .new \u53C2\u8003\u6E05\u5355\uFF08\u5171 " + d(l.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    l.value.skippedFiles.length > 0 ? (n(), g(Pe, {
                      key: 0,
                      data: l.value.skippedFiles,
                      size: "small",
                      border: ""
                    }, {
                      default: r(() => [
                        i(G, {
                          label: "\u73B0\u7F51\u4FDD\u7559\u6587\u4EF6",
                          prop: "relativePath",
                          "min-width": "165"
                        }),
                        i(G, {
                          label: "\u5904\u7406\u52A8\u4F5C",
                          width: "155"
                        }, {
                          default: r(({ row: a }) => [
                            i(u, {
                              type: Y(a.action).type,
                              size: "small"
                            }, {
                              default: r(() => [
                                o(d(Y(a.action).label), 1)
                              ]),
                              _: 2
                            }, 1032, [
                              "type"
                            ])
                          ]),
                          _: 1
                        }),
                        i(G, {
                          label: "\u65B0\u7248\u672C\u53C2\u8003\u6587\u4EF6 (.new)",
                          prop: "newFileRelativePath",
                          "min-width": "175"
                        }, {
                          default: r(({ row: a }) => [
                            a.newFileRelativePath ? (n(), v("div", Pt, [
                              s("code", Ct, d(a.newFileRelativePath), 1),
                              l.value.isTerminal ? (n(), g(y, {
                                key: 0,
                                link: "",
                                type: "primary",
                                size: "small",
                                onClick: (se) => te(a.relativePath)
                              }, {
                                default: r(() => [
                                  o(" \u5BF9\u6BD4 ")
                                ]),
                                _: 2
                              }, 1032, [
                                "onClick"
                              ])) : p("", true)
                            ])) : (n(), v("span", Bt, "-"))
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "data"
                    ])) : (n(), v("div", Tt, " \u672C\u6B21\u5347\u7EA7\u5305\u672A\u547D\u4E2D\u9700\u8981\u4FDD\u7559\u8DF3\u8FC7\u7684\u73B0\u7F51\u6587\u4EF6\u3002 "))
                  ])) : p("", true)
                ])) : p("", true)
              ])) : p("", true)
            ];
          }),
          _: 1
        }, 8, [
          "modelValue",
          "title"
        ]);
      };
    }
  });
}));
export {
  Rt as _,
  __tla
};
