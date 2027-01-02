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
import { d as Ve, v as h, q as g, J as Ne, L as Be, aO as Fe, r as p, o as i, h as m, i as n, c as f, b as u, f as a, U as d, g as o, V as c, Q as j, R as H, aA as $, aP as Re, __tla as __tla_0 } from "./index-BB8OL6Yx.js";
import { _ as Ue, __tla as __tla_1 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-B0bDDqgq.js";
import { m as Le, __tla as __tla_2 } from "./service-CzKZfLNw.js";
import { g as Me, a as De, r as Ie, b as Ae, u as Ee, j as je, e as He, __tla as __tla_3 } from "./upgrade-D4bY1Zus.js";
let Et;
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
  let Oe, We, qe, Ze, Ge, Je, Ke, Qe, Xe, Ye, et, tt, lt, at, st, it, nt, ot, rt, ut, dt, ct, vt, pt, mt, ft, _t, gt, yt, ht, bt, kt, xt, wt, St, Ct, Tt, Pt, zt, $t, Vt, Nt, Bt, Ft, Rt, Ut, Lt;
  Oe = {
    key: 0,
    class: "flex flex-col gap-4"
  };
  We = {
    class: "font-mono font-medium"
  };
  qe = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3"
  };
  Ze = {
    class: "flex items-center justify-between gap-2 mb-2"
  };
  Ge = a("div", {
    class: "text-xs font-medium text-gray-600 dark:text-gray-300"
  }, [
    o(" \u5F53\u524D\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355\uFF08\u4E0D\u8986\u76D6\u3001\u4E0D\u5220\u9664\u7EBF\u4E0A\u72EC\u6709\u6587\u4EF6\u5982 "),
    a("code", null, ".pfx"),
    o("\uFF0C\u65B0\u5305\u540C\u540D\u6587\u4EF6\u53E6\u5B58\u4E3A "),
    a("code", null, ".new"),
    o("\uFF09 ")
  ], -1);
  Je = {
    class: "flex flex-wrap gap-1.5"
  };
  Ke = {
    key: 0,
    class: "text-xs text-gray-400"
  };
  Qe = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  Xe = a("div", {
    class: "text-sm font-medium"
  }, "1. \u4E0A\u4F20 .zip \u5347\u7EA7\u5305\u5E76\u6267\u884C\u5B89\u5168\u9884\u68C0", -1);
  Ye = a("div", {
    class: "py-2"
  }, [
    a("div", {
      class: "text-sm text-gray-600 dark:text-gray-300"
    }, [
      o(" \u5C06 "),
      a("strong", null, ".zip"),
      o(" \u5347\u7EA7\u5305\u62D6\u62FD\u5230\u6B64\u5904\uFF0C\u6216 "),
      a("span", {
        class: "text-blue-500"
      }, "\u70B9\u51FB\u9009\u62E9\u6587\u4EF6")
    ]),
    a("div", {
      class: "text-xs text-gray-400 mt-1"
    }, " \u670D\u52A1\u7AEF\u5B9E\u65F6\u6267\u884C ZipSlip / ZipBomb / \u7B26\u53F7\u94FE\u63A5 / \u5927\u5C0F\u5199\u51B2\u7A81\u5B89\u5168\u9884\u68C0\u5E76\u8BA1\u7B97 SHA256 ")
  ], -1);
  et = {
    key: 2,
    class: "bg-green-50 dark:bg-green-900/20 border border-green-200 dark:border-green-800 rounded p-3 text-xs flex flex-col gap-1.5"
  };
  tt = {
    class: "flex items-center justify-between gap-2"
  };
  lt = {
    class: "font-medium text-green-700 dark:text-green-300"
  };
  at = {
    class: "text-gray-600 dark:text-gray-300 break-all"
  };
  st = {
    class: "font-mono"
  };
  it = {
    class: "flex flex-wrap items-center gap-1 mt-0.5"
  };
  nt = a("span", {
    class: "text-gray-500"
  }, "\u9876\u5C42\u6761\u76EE\u9884\u89C8\uFF1A", -1);
  ot = {
    key: 0,
    class: "text-gray-400"
  };
  rt = {
    key: 0,
    class: "text-amber-600 dark:text-amber-400 mt-0.5"
  };
  ut = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  dt = a("div", {
    class: "text-sm font-medium"
  }, "2. \u914D\u7F6E\u5347\u7EA7\u53C2\u6570", -1);
  ct = {
    class: "text-xs text-gray-400 mt-1 w-full"
  };
  vt = a("span", {
    class: "text-xs text-gray-400 ml-2"
  }, " \u4EC5\u5F53\u5305\u5185\u5168\u90E8\u5185\u5BB9\u4F4D\u4E8E\u552F\u4E00\u9876\u5C42\u6587\u4EF6\u5939\u4E0B\u65F6\u5265\u79BB\u8BE5\u5C42 ", -1);
  pt = a("span", {
    class: "text-xs text-gray-400 ml-2"
  }, " \u542F\u52A8\u5931\u8D25\u6216\u5065\u5EB7\u89C2\u5BDF\u671F\u5D29\u6E83\u65F6\u81EA\u52A8\u4F7F\u7528\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u6062\u590D ", -1);
  mt = {
    class: "flex items-center justify-between gap-2"
  };
  ft = {
    key: 0,
    class: "text-xs text-blue-500"
  };
  _t = {
    key: 1
  };
  gt = {
    key: 0,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  yt = {
    class: "flex flex-wrap items-center justify-between gap-2"
  };
  ht = {
    class: "flex flex-wrap items-center gap-2"
  };
  bt = a("div", {
    class: "text-sm font-medium"
  }, "3. \u5B9E\u65F6\u6267\u884C\u8FDB\u5EA6\u4E0E\u7ED3\u679C", -1);
  kt = {
    class: "flex flex-wrap items-center gap-2"
  };
  xt = {
    class: "text-xs text-gray-500"
  };
  wt = {
    key: 1,
    class: "flex items-center justify-between gap-2 px-3 py-2 rounded bg-amber-50 dark:bg-amber-900/20 border border-amber-200 dark:border-amber-800 text-xs"
  };
  St = a("span", {
    class: "text-amber-700 dark:text-amber-300"
  }, [
    o(" \u68C0\u6D4B\u5230\u4FDD\u7559\u914D\u7F6E\u6587\u4EF6\u5DF2\u53E6\u5B58\u65B0\u7248\u53C2\u8003\uFF08"),
    a("code", null, ".new"),
    o("\uFF09\uFF0C\u5EFA\u8BAE\u5BF9\u6BD4\u5E76\u6309\u9700\u5408\u5E76\u65B0\u914D\u7F6E\u9879\u3002 ")
  ], -1);
  Ct = {
    key: 2,
    class: "text-xs text-gray-500 break-all"
  };
  Tt = {
    class: "font-mono"
  };
  Pt = a("div", {
    class: "text-xs font-medium text-gray-500 mb-2"
  }, "\u9636\u6BB5\u6B65\u9AA4\u65F6\u95F4\u8F74", -1);
  zt = {
    class: "text-xs font-medium"
  };
  $t = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  Vt = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  Nt = {
    key: 3
  };
  Bt = {
    class: "text-xs font-medium text-gray-500 mb-2"
  };
  Ft = {
    key: 0,
    class: "flex items-center justify-between gap-2"
  };
  Rt = {
    class: "font-mono text-xs truncate"
  };
  Ut = {
    key: 1,
    class: "text-gray-400"
  };
  Lt = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  Et = Ve({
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
    setup(ce, { emit: ve }) {
      const v = ce, R = ve, Y = h({
        get: () => v.visible,
        set: (e) => R("update:visible", e)
      }), O = g(false), W = g(false), V = g([]), C = g(false), w = g(0), S = g(""), _ = g(null), T = g(""), N = g(false), B = g(true), P = g(false), F = h(() => {
        var _a;
        return ((_a = v.service) == null ? void 0 : _a.deployMode) === "WebDirectory";
      }), U = g(false), k = g(""), ee = g(""), t = g(null), q = g(false);
      let L = null, M = false;
      const b = h(() => U.value || t.value !== null && !t.value.isTerminal), te = h(() => {
        var _a, _b, _c, _d;
        return (_d = (_c = (_a = t.value) == null ? void 0 : _a.deployMode) != null ? _c : (_b = v.service) == null ? void 0 : _b.deployMode) != null ? _d : "WindowsService";
      }), Z = h(() => {
        var _a, _b, _c, _d;
        return (_d = (_c = (_a = t.value) == null ? void 0 : _a.healthCheckType) != null ? _c : (_b = v.service) == null ? void 0 : _b.healthCheckType) != null ? _d : "None";
      }), G = h(() => {
        var _a, _b, _c;
        return Me(te.value, (_b = (_a = t.value) == null ? void 0 : _a.operationType) != null ? _b : "Upgrade", Z.value, (_c = t.value) == null ? void 0 : _c.steps);
      }), le = h(() => {
        var _a;
        return De(te.value, Z.value, (_a = t.value) == null ? void 0 : _a.steps);
      }), pe = h(() => Ie(t.value, G.value)), me = h(() => {
        var _a;
        return Ae((_a = t.value) == null ? void 0 : _a.status);
      }), ae = h(() => {
        var _a, _b;
        return ((_b = (((_a = t.value) == null ? void 0 : _a.skippedFiles) || []).find((r) => !!r.newFileRelativePath)) == null ? void 0 : _b.relativePath) || "";
      }), se = {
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
      function fe(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function J(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function D(e, l) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (e == null ? void 0 : e.message) || l;
      }
      function ie(e) {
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
      function z() {
        L !== null && (clearInterval(L), L = null), q.value = false, M = false;
      }
      function ne(e) {
        return __async(this, null, function* () {
          if (!(M || !e)) {
            M = true;
            try {
              const r = (yield He(e)).data;
              t.value = r, r.isTerminal && (z(), r.status === "Succeeded" ? $(`\u670D\u52A1\u300C${r.serviceName}\u300D\u5347\u7EA7\u6210\u529F`, {
                type: "success"
              }) : r.status === "RolledBack" ? $("\u5347\u7EA7\u5065\u5EB7\u68C0\u67E5\u672A\u901A\u8FC7\uFF0C\u5DF2\u81EA\u52A8\u56DE\u6EDA\u5E76\u6062\u590D\u65E7\u7248\u672C\u8FD0\u884C", {
                type: "warning"
              }) : $(r.errorMessage || "\u5347\u7EA7\u6267\u884C\u5931\u8D25\uFF0C\u8BF7\u67E5\u770B\u6B65\u9AA4\u660E\u7EC6", {
                type: "error"
              }), R("completed", r));
            } catch (l) {
              k.value = D(l, "\u8F6E\u8BE2\u5347\u7EA7\u8FDB\u5EA6\u5931\u8D25");
            } finally {
              M = false;
            }
          }
        });
      }
      function _e(e) {
        z(), ee.value = e, q.value = true, ne(e), L = setInterval(() => {
          ne(e);
        }, 1e3);
      }
      function ge() {
        var _a, _b, _c;
        z(), C.value = false, w.value = 0, S.value = "", _.value = null, T.value = "", N.value = false, B.value = (_b = (_a = v.service) == null ? void 0 : _a.autoRollbackOnFail) != null ? _b : true, P.value = false, U.value = false, k.value = "", ee.value = "", t.value = null, V.value = [
          ...((_c = v.service) == null ? void 0 : _c.preservePatterns) || []
        ];
      }
      function ye(e) {
        return __async(this, null, function* () {
          if (v.service) {
            W.value = true;
            try {
              const l = yield Le(v.service.id, e);
              V.value = l.data.preservePatterns || [], $("\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355\u5DF2\u66F4\u65B0\uFF0C\u672C\u6B21\u5347\u7EA7\u5C06\u7ACB\u5373\u751F\u6548", {
                type: "success"
              }), R("preserve-updated");
            } catch (l) {
              $(D(l, "\u66F4\u65B0\u4FDD\u7559\u767D\u540D\u5355\u5931\u8D25"), {
                type: "error"
              });
            } finally {
              W.value = false;
            }
          }
        });
      }
      function he(e) {
        return __async(this, null, function* () {
          if (!v.service) return;
          const l = e.file;
          if (!l.name.toLowerCase().endsWith(".zip")) {
            S.value = "\u4EC5\u652F\u6301\u4E0A\u4F20 .zip \u683C\u5F0F\u7684\u5347\u7EA7\u5305\u6587\u4EF6\u3002";
            return;
          }
          C.value = true, w.value = 0, S.value = "", _.value = null, t.value = null, k.value = "";
          try {
            const r = yield Ee(v.service.id, l, (x) => {
              w.value = x;
            });
            _.value = r.data, w.value = 100, N.value = r.data.suggestedStripTopLevel, $("\u5347\u7EA7\u5305\u4E0A\u4F20\u4E0E\u5B89\u5168\u9884\u68C0\u901A\u8FC7", {
              type: "success"
            });
          } catch (r) {
            S.value = D(r, "\u5347\u7EA7\u5305\u4E0A\u4F20\u6216\u5B89\u5168\u9884\u68C0\u5931\u8D25"), _.value = null;
          } finally {
            C.value = false;
          }
        });
      }
      function be() {
        return __async(this, null, function* () {
          var _a, _b, _c;
          if (!v.service || !_.value) return;
          const e = T.value.trim() ? `\u76EE\u6807\u7248\u672C\uFF1A${T.value.trim()}\uFF0C` : "", l = P.value ? "\u3010\u589E\u91CF\u8986\u76D6\uFF1A\u4E0D\u5220\u9664\u8001\u76EE\u5F55\u5176\u4ED6\u6587\u4EF6\u3011" : "\u3010\u955C\u50CF\u66FF\u6362\uFF1A\u53D7\u767D\u540D\u5355\u4FDD\u62A4\u3011", r = F.value ? Z.value !== "None" ? `\u5C06\u4F9D\u6B21\u6267\u884C\u65E5\u671F\u5907\u4EFD\u3001\u76EE\u5F55\u6587\u4EF6\u66FF\u6362${l}\u4E0E\u5E94\u7528\u7EA7\u5065\u5EB7\u89C2\u5BDF\uFF08\u8DF3\u8FC7\u505C\u670D/\u542F\u670D\uFF09\u3002` : `\u5C06\u4F9D\u6B21\u6267\u884C\u65E5\u671F\u5907\u4EFD\u4E0E\u76EE\u5F55\u6587\u4EF6\u66FF\u6362${l}\uFF08\u7EAF\u76EE\u5F55\u53D1\u5E03\uFF0C\u8DF3\u8FC7\u505C\u670D/\u542F\u670D\uFF09\u3002` : `\u5C06\u4F9D\u6B21\u6267\u884C\u505C\u670D\u3001\u65E5\u671F\u5907\u4EFD\u3001\u76EE\u5F55\u6587\u4EF6\u90E8\u7F72${l}\u3001\u542F\u52A8\u4E0E\u5065\u5EB7\u89C2\u5BDF\u3002`, x = B.value ? "\u5931\u8D25\u65F6\u5C06\u81EA\u52A8\u56DE\u6EDA\u81F3\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u3002" : "\u5DF2\u5173\u95ED\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA\uFF0C\u8BF7\u6CE8\u610F\u98CE\u9669\u3002";
          try {
            yield Re.confirm(`\u786E\u5B9A\u5BF9\u300C${v.service.serviceName}\u300D\u6267\u884C\u5B89\u5168\u53D1\u5E03\u5417\uFF1F${e}${r}${x}`, "\u786E\u8BA4\u5F00\u59CB\u5B89\u5168\u53D1\u5E03", {
              confirmButtonText: "\u786E\u8BA4\u5F00\u59CB\u53D1\u5E03",
              cancelButtonText: "\u53D6\u6D88",
              type: "warning"
            });
          } catch (e2) {
            return;
          }
          U.value = true, k.value = "", t.value = null;
          try {
            const y = (yield je(v.service.id, {
              packageToken: _.value.packageToken,
              targetVersion: T.value.trim() || void 0,
              stripTopLevelDirectory: N.value,
              autoRollbackOnFail: B.value,
              incrementalOverlay: P.value
            })).data, A = (_a = v.service.healthCheckType) != null ? _a : "None", K = F.value && A === "None" ? 0 : (_b = v.service.healthCheckSeconds) != null ? _b : 15;
            t.value = {
              upgradeLogId: y.upgradeLogId,
              serviceId: y.serviceId,
              serviceName: y.serviceName,
              deployMode: (_c = v.service.deployMode) != null ? _c : "WindowsService",
              healthCheckType: A,
              operationType: y.operationType,
              status: y.status,
              isTerminal: false,
              currentStageIndex: 0,
              totalStages: G.value.length,
              healthCheckSeconds: K,
              healthCheckRemainingSeconds: null,
              autoRolledBack: false,
              durationMs: 0,
              startedAt: y.startedAt,
              steps: [],
              skippedFiles: []
            }, _e(y.upgradeLogId);
          } catch (I) {
            k.value = D(I, "\u63D0\u4EA4\u5F02\u6B65\u5347\u7EA7\u4EFB\u52A1\u5931\u8D25");
          } finally {
            U.value = false;
          }
        });
      }
      function oe(e) {
        if (!v.service) return;
        const l = e || ae.value;
        l && R("open-config-diff", {
          serviceId: v.service.id,
          relativePath: l
        });
      }
      return Ne(() => {
        var _a;
        return [
          v.visible,
          (_a = v.service) == null ? void 0 : _a.id
        ];
      }, ([e, l]) => {
        if (!e) {
          z();
          return;
        }
        e && l && ge();
      }), Be(() => {
        z();
      }), Fe(() => {
        z();
      }), (e, l) => {
        var _a, _b;
        const r = p("el-tag"), x = p("el-descriptions-item"), I = p("el-descriptions"), y = p("el-button"), A = p("el-upload"), K = p("el-progress"), Q = p("el-alert"), ke = p("el-input"), E = p("el-form-item"), re = p("el-radio-button"), xe = p("el-radio-group"), ue = p("el-switch"), we = p("el-form"), Se = p("el-step"), Ce = p("el-steps"), Te = p("el-timeline-item"), Pe = p("el-timeline"), X = p("el-table-column"), ze = p("el-table"), $e = p("el-drawer");
        return i(), m($e, {
          modelValue: Y.value,
          "onUpdate:modelValue": l[9] || (l[9] = (s) => Y.value = s),
          title: `\u5B89\u5168\u5347\u7EA7 \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "760px",
          "destroy-on-close": ""
        }, {
          default: n(() => {
            var _a2, _b2;
            return [
              e.service ? (i(), f("div", Oe, [
                u(I, {
                  column: 2,
                  border: "",
                  size: "small"
                }, {
                  default: n(() => [
                    u(x, {
                      label: "\u670D\u52A1/\u9879\u76EE\u540D"
                    }, {
                      default: n(() => [
                        a("span", We, d(e.service.serviceName), 1),
                        F.value ? (i(), m(r, {
                          key: 0,
                          size: "small",
                          type: "primary",
                          effect: "light",
                          class: "ml-2"
                        }, {
                          default: n(() => [
                            o(" Web / \u76EE\u5F55\u53D1\u5E03 ")
                          ]),
                          _: 1
                        })) : c("", true)
                      ]),
                      _: 1
                    }),
                    u(x, {
                      label: "\u5F53\u524D\u7248\u672C"
                    }, {
                      default: n(() => [
                        o(d(e.service.currentVersion || "-"), 1)
                      ]),
                      _: 1
                    }),
                    F.value ? c("", true) : (i(), m(x, {
                      key: 0,
                      label: "\u505C\u670D\u8D85\u65F6"
                    }, {
                      default: n(() => {
                        var _a3;
                        return [
                          o(d((_a3 = e.service.stopTimeoutSeconds) != null ? _a3 : 30) + " \u79D2 ", 1)
                        ];
                      }),
                      _: 1
                    })),
                    !F.value || e.service.healthCheckType && e.service.healthCheckType !== "None" ? (i(), m(x, {
                      key: 1,
                      label: "\u5065\u5EB7\u89C2\u5BDF\u7A97\u53E3"
                    }, {
                      default: n(() => {
                        var _a3;
                        return [
                          o(d((_a3 = e.service.healthCheckSeconds) != null ? _a3 : 15) + " \u79D2 ", 1),
                          e.service.healthCheckType && e.service.healthCheckType !== "None" ? (i(), m(r, {
                            key: 0,
                            size: "small",
                            type: "success",
                            effect: "plain",
                            class: "ml-1.5"
                          }, {
                            default: n(() => [
                              o(d(e.service.healthCheckType) + " \u63A2\u6D3B ", 1)
                            ]),
                            _: 1
                          })) : c("", true)
                        ];
                      }),
                      _: 1
                    })) : c("", true)
                  ]),
                  _: 1
                }),
                a("div", qe, [
                  a("div", Ze, [
                    Ge,
                    u(y, {
                      size: "small",
                      type: "primary",
                      plain: "",
                      loading: W.value,
                      disabled: b.value,
                      onClick: l[0] || (l[0] = (s) => O.value = true)
                    }, {
                      default: n(() => [
                        o(" \u4ECE\u8001\u76EE\u5F55\u9009\u62E9 ")
                      ]),
                      _: 1
                    }, 8, [
                      "loading",
                      "disabled"
                    ])
                  ]),
                  a("div", Je, [
                    (i(true), f(j, null, H(V.value, (s) => (i(), m(r, {
                      key: s,
                      size: "small",
                      type: "success",
                      effect: "light"
                    }, {
                      default: n(() => [
                        o(d(s), 1)
                      ]),
                      _: 2
                    }, 1024))), 128)),
                    V.value.length === 0 ? (i(), f("span", Ke, " \u6682\u672A\u914D\u7F6E\u4FDD\u7559\u767D\u540D\u5355\uFF08\u70B9\u51FB\u53F3\u4FA7\u300C\u4ECE\u8001\u76EE\u5F55\u9009\u62E9\u300D\u52FE\u9009\u9700\u4FDD\u62A4\u7684\u76EE\u5F55\u4E0E\u6587\u4EF6\uFF09 ")) : c("", true)
                  ])
                ]),
                u(Ue, {
                  visible: O.value,
                  "onUpdate:visible": l[1] || (l[1] = (s) => O.value = s),
                  "service-id": e.service.id,
                  "model-value": V.value,
                  title: "\u4ECE\u8001\u7A0B\u5E8F\u76EE\u5F55\u9009\u62E9\u4E0D\u66FF\u6362 / \u4E0D\u5220\u9664\u7684\u76EE\u5F55\u548C\u6587\u4EF6",
                  onConfirm: ye
                }, null, 8, [
                  "visible",
                  "service-id",
                  "model-value"
                ]),
                a("div", Qe, [
                  Xe,
                  u(A, {
                    drag: "",
                    action: "",
                    accept: ".zip",
                    "show-file-list": false,
                    disabled: C.value || b.value,
                    "http-request": he
                  }, {
                    default: n(() => [
                      Ye
                    ]),
                    _: 1
                  }, 8, [
                    "disabled"
                  ]),
                  C.value || w.value > 0 && w.value < 100 ? (i(), m(K, {
                    key: 0,
                    percentage: w.value,
                    "stroke-width": 8
                  }, null, 8, [
                    "percentage"
                  ])) : c("", true),
                  S.value ? (i(), m(Q, {
                    key: 1,
                    type: "error",
                    "show-icon": "",
                    title: S.value,
                    onClose: l[2] || (l[2] = (s) => S.value = "")
                  }, null, 8, [
                    "title"
                  ])) : c("", true),
                  _.value ? (i(), f("div", et, [
                    a("div", tt, [
                      a("span", lt, " \u9884\u68C0\u901A\u8FC7\uFF1A" + d(_.value.fileName), 1),
                      u(r, {
                        size: "small",
                        type: "success"
                      }, {
                        default: n(() => [
                          o(d(fe(_.value.sizeBytes)) + " \xB7 " + d(_.value.entryCount) + " \u6761\u76EE ", 1)
                        ]),
                        _: 1
                      })
                    ]),
                    a("div", at, [
                      o(" SHA256\uFF1A"),
                      a("code", st, d(_.value.sha256), 1)
                    ]),
                    a("div", it, [
                      nt,
                      (i(true), f(j, null, H(_.value.topLevelEntries.slice(0, 12), (s) => (i(), m(r, {
                        key: s,
                        size: "small",
                        effect: "plain"
                      }, {
                        default: n(() => [
                          o(d(s), 1)
                        ]),
                        _: 2
                      }, 1024))), 128)),
                      _.value.topLevelEntries.length > 12 ? (i(), f("span", ot, " \u7B49\u5171 " + d(_.value.topLevelEntries.length) + " \u9879 ", 1)) : c("", true)
                    ]),
                    _.value.suggestedStripTopLevel ? (i(), f("div", rt, " \u63D0\u793A\uFF1A\u68C0\u6D4B\u5230\u538B\u7F29\u5305\u6240\u6709\u6587\u4EF6\u5305\u88F9\u5728\u5355\u4E00\u9876\u5C42\u76EE\u5F55\u300C" + d(_.value.topLevelEntries[0]) + "\u300D\u4E0B\uFF0C\u5DF2\u81EA\u52A8\u5EFA\u8BAE\u5F00\u542F\u9876\u5C42\u76EE\u5F55\u5265\u79BB\u3002 ", 1)) : c("", true)
                  ])) : c("", true)
                ]),
                a("div", ut, [
                  dt,
                  u(we, {
                    "label-width": "140px",
                    size: "small"
                  }, {
                    default: n(() => [
                      u(E, {
                        label: "\u76EE\u6807\u7248\u672C\u53F7"
                      }, {
                        default: n(() => [
                          u(ke, {
                            modelValue: T.value,
                            "onUpdate:modelValue": l[3] || (l[3] = (s) => T.value = s),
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
                      u(E, {
                        label: "\u6587\u4EF6\u66FF\u6362\u65B9\u5F0F"
                      }, {
                        default: n(() => [
                          u(xe, {
                            modelValue: P.value,
                            "onUpdate:modelValue": l[4] || (l[4] = (s) => P.value = s),
                            disabled: b.value
                          }, {
                            default: n(() => [
                              u(re, {
                                value: false
                              }, {
                                default: n(() => [
                                  o("\u955C\u50CF\u66FF\u6362\uFF08\u63A8\u8350\uFF09")
                                ]),
                                _: 1
                              }),
                              u(re, {
                                value: true
                              }, {
                                default: n(() => [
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
                          a("div", ct, d(P.value ? "\u53EA\u8986\u76D6/\u65B0\u589E\u538B\u7F29\u5305\u5185\u7684\u6587\u4EF6\uFF0C\u7EDD\u4E0D\u5220\u9664\u8001\u76EE\u5F55\u4E2D\u7684\u5176\u4ED6\u6587\u4EF6\uFF08\u9002\u5408\u5C40\u90E8\u8865\u4E01/\u589E\u91CF\u66F4\u65B0\uFF09" : "\u6309\u65B0\u5305\u5B8C\u6574\u540C\u6B65\u76EE\u5F55\uFF0C\u6E05\u7406\u65E7\u6587\u4EF6\u4F46\u4E25\u683C\u4FDD\u62A4\u4E0A\u65B9\u4FDD\u7559\u767D\u540D\u5355\u4E2D\u7684\u76EE\u5F55\u4E0E\u6587\u4EF6"), 1)
                        ]),
                        _: 1
                      }),
                      u(E, {
                        label: "\u5265\u79BB\u5355\u5C42\u9876\u5C42\u76EE\u5F55"
                      }, {
                        default: n(() => [
                          u(ue, {
                            modelValue: N.value,
                            "onUpdate:modelValue": l[5] || (l[5] = (s) => N.value = s),
                            disabled: b.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          vt
                        ]),
                        _: 1
                      }),
                      u(E, {
                        label: "\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA"
                      }, {
                        default: n(() => [
                          u(ue, {
                            modelValue: B.value,
                            "onUpdate:modelValue": l[6] || (l[6] = (s) => B.value = s),
                            disabled: b.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          pt
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  a("div", mt, [
                    q.value ? (i(), f("span", ft, " \u540E\u53F0\u4EFB\u52A1\u6267\u884C\u4E2D\uFF08\u6BCF\u79D2\u81EA\u52A8\u5237\u65B0\u8FDB\u5EA6\uFF0C\u5173\u95ED\u62BD\u5C49\u4E0D\u4F1A\u4E2D\u65AD\u5347\u7EA7\uFF09 ")) : (i(), f("span", _t)),
                    u(y, {
                      type: "primary",
                      loading: b.value,
                      disabled: !_.value || C.value || b.value,
                      onClick: be
                    }, {
                      default: n(() => [
                        o(d(b.value ? "\u5347\u7EA7\u6267\u884C\u4E2D..." : "\u5F00\u59CB\u5B89\u5168\u5347\u7EA7"), 1)
                      ]),
                      _: 1
                    }, 8, [
                      "loading",
                      "disabled"
                    ])
                  ]),
                  k.value ? (i(), m(Q, {
                    key: 0,
                    type: "error",
                    "show-icon": "",
                    title: k.value,
                    onClose: l[7] || (l[7] = (s) => k.value = "")
                  }, null, 8, [
                    "title"
                  ])) : c("", true)
                ]),
                t.value ? (i(), f("div", gt, [
                  a("div", yt, [
                    a("div", ht, [
                      bt,
                      le.value ? (i(), m(r, {
                        key: 0,
                        size: "small",
                        type: "info",
                        effect: "plain"
                      }, {
                        default: n(() => [
                          o(d(le.value), 1)
                        ]),
                        _: 1
                      })) : c("", true)
                    ]),
                    a("div", kt, [
                      u(r, {
                        type: (_b2 = (_a2 = se[t.value.status]) == null ? void 0 : _a2.type) != null ? _b2 : "info",
                        size: "small"
                      }, {
                        default: n(() => {
                          var _a3, _b3;
                          return [
                            o(d((_b3 = (_a3 = se[t.value.status]) == null ? void 0 : _a3.label) != null ? _b3 : t.value.status), 1)
                          ];
                        }),
                        _: 1
                      }, 8, [
                        "type"
                      ]),
                      t.value.status === "HealthChecking" && t.value.healthCheckRemainingSeconds != null ? (i(), m(r, {
                        key: 0,
                        type: "warning",
                        effect: "dark",
                        size: "small"
                      }, {
                        default: n(() => [
                          o(" \u5065\u5EB7\u89C2\u5BDF\u5012\u8BA1\u65F6\uFF1A" + d(t.value.healthCheckRemainingSeconds) + "s / " + d(t.value.healthCheckSeconds) + "s ", 1)
                        ]),
                        _: 1
                      })) : c("", true),
                      t.value.autoRolledBack ? (i(), m(r, {
                        key: 1,
                        size: "small",
                        type: "warning"
                      }, {
                        default: n(() => [
                          o(" \u5DF2\u89E6\u53D1\u81EA\u52A8\u56DE\u6EDA ")
                        ]),
                        _: 1
                      })) : c("", true),
                      a("span", xt, " \u8017\u65F6 " + d(J(t.value.durationMs)), 1)
                    ])
                  ]),
                  u(Ce, {
                    active: pe.value,
                    "process-status": me.value,
                    "finish-status": "success",
                    "align-center": "",
                    simple: ""
                  }, {
                    default: n(() => [
                      (i(true), f(j, null, H(G.value, (s) => (i(), m(Se, {
                        key: s.key,
                        title: s.title
                      }, null, 8, [
                        "title"
                      ]))), 128))
                    ]),
                    _: 1
                  }, 8, [
                    "active",
                    "process-status"
                  ]),
                  t.value.isTerminal ? (i(), m(Q, {
                    key: 0,
                    type: t.value.status === "Succeeded" ? "success" : t.value.autoRolledBack ? "warning" : "error",
                    "show-icon": "",
                    closable: false,
                    title: t.value.status === "Succeeded" ? `\u5347\u7EA7\u5DF2\u5B8C\u6210\uFF08\u603B\u8017\u65F6 ${J(t.value.durationMs)}\uFF09` : t.value.autoRolledBack ? "\u5347\u7EA7\u672A\u901A\u8FC7\u5065\u5EB7\u68C0\u67E5\uFF0C\u5DF2\u81EA\u52A8\u56DE\u6EDA\u81F3\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u5E76\u6062\u590D\u8FD0\u884C" : "\u5347\u7EA7\u6267\u884C\u5931\u8D25",
                    description: t.value.errorMessage || void 0
                  }, null, 8, [
                    "type",
                    "title",
                    "description"
                  ])) : c("", true),
                  t.value.isTerminal && ae.value ? (i(), f("div", wt, [
                    St,
                    u(y, {
                      type: "warning",
                      size: "small",
                      onClick: l[8] || (l[8] = (s) => oe())
                    }, {
                      default: n(() => [
                        o(" \u524D\u5F80\u914D\u7F6E\u5BF9\u6BD4 .new ")
                      ]),
                      _: 1
                    })
                  ])) : c("", true),
                  t.value.backupPath ? (i(), f("div", Ct, [
                    o(" \u672C\u6B21\u65E5\u671F\u5907\u4EFD\u76EE\u5F55\uFF1A"),
                    a("code", Tt, d(t.value.backupPath), 1)
                  ])) : c("", true),
                  a("div", null, [
                    Pt,
                    t.value.steps.length > 0 ? (i(), m(Pe, {
                      key: 0
                    }, {
                      default: n(() => [
                        (i(true), f(j, null, H(t.value.steps, (s, de) => (i(), m(Te, {
                          key: de,
                          type: s.isCompleted === false ? "primary" : s.isSuccess ? "success" : "danger",
                          timestamp: `${s.startedAt} \xB7 ${J(s.durationMs)}`
                        }, {
                          default: n(() => [
                            a("div", zt, [
                              a("span", null, d(s.stepName), 1),
                              u(r, {
                                size: "small",
                                effect: "plain",
                                class: "ml-1.5"
                              }, {
                                default: n(() => [
                                  o(d(s.stage), 1)
                                ]),
                                _: 2
                              }, 1024),
                              s.isCompleted === false ? (i(), m(r, {
                                key: 0,
                                size: "small",
                                type: "primary",
                                effect: "light",
                                class: "ml-1.5"
                              }, {
                                default: n(() => [
                                  o(" \u6267\u884C\u4E2D ")
                                ]),
                                _: 1
                              })) : c("", true)
                            ]),
                            a("div", $t, d(s.message), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type",
                          "timestamp"
                        ]))), 128))
                      ]),
                      _: 1
                    })) : (i(), f("div", Vt, "\u6B63\u5728\u7B49\u5F85\u540E\u53F0\u6267\u884C\u5668\u5199\u5165\u9996\u6761\u6B65\u9AA4..."))
                  ]),
                  t.value.isTerminal || t.value.skippedFiles.length > 0 ? (i(), f("div", Nt, [
                    a("div", Bt, " \u4FDD\u7559\u767D\u540D\u5355\u8DF3\u8FC7\u4E0E .new \u53C2\u8003\u6E05\u5355\uFF08\u5171 " + d(t.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    t.value.skippedFiles.length > 0 ? (i(), m(ze, {
                      key: 0,
                      data: t.value.skippedFiles,
                      size: "small",
                      border: ""
                    }, {
                      default: n(() => [
                        u(X, {
                          label: "\u73B0\u7F51\u4FDD\u7559\u6587\u4EF6",
                          prop: "relativePath",
                          "min-width": "165"
                        }),
                        u(X, {
                          label: "\u5904\u7406\u52A8\u4F5C",
                          width: "155"
                        }, {
                          default: n(({ row: s }) => [
                            u(r, {
                              type: ie(s.action).type,
                              size: "small"
                            }, {
                              default: n(() => [
                                o(d(ie(s.action).label), 1)
                              ]),
                              _: 2
                            }, 1032, [
                              "type"
                            ])
                          ]),
                          _: 1
                        }),
                        u(X, {
                          label: "\u65B0\u7248\u672C\u53C2\u8003\u6587\u4EF6 (.new)",
                          prop: "newFileRelativePath",
                          "min-width": "175"
                        }, {
                          default: n(({ row: s }) => [
                            s.newFileRelativePath ? (i(), f("div", Ft, [
                              a("code", Rt, d(s.newFileRelativePath), 1),
                              t.value.isTerminal ? (i(), m(y, {
                                key: 0,
                                link: "",
                                type: "primary",
                                size: "small",
                                onClick: (de) => oe(s.relativePath)
                              }, {
                                default: n(() => [
                                  o(" \u5BF9\u6BD4 ")
                                ]),
                                _: 2
                              }, 1032, [
                                "onClick"
                              ])) : c("", true)
                            ])) : (i(), f("span", Ut, "-"))
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "data"
                    ])) : (i(), f("div", Lt, " \u672C\u6B21\u5347\u7EA7\u5305\u672A\u547D\u4E2D\u9700\u8981\u4FDD\u7559\u8DF3\u8FC7\u7684\u73B0\u7F51\u6587\u4EF6\u3002 "))
                  ])) : c("", true)
                ])) : c("", true)
              ])) : c("", true)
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
  Et as _,
  __tla
};
