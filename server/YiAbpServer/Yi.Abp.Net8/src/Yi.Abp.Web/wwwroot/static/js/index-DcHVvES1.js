var __defProp = Object.defineProperty;
var __defProps = Object.defineProperties;
var __getOwnPropDescs = Object.getOwnPropertyDescriptors;
var __getOwnPropSymbols = Object.getOwnPropertySymbols;
var __hasOwnProp = Object.prototype.hasOwnProperty;
var __propIsEnum = Object.prototype.propertyIsEnumerable;
var __defNormalProp = (obj, key, value) => key in obj ? __defProp(obj, key, { enumerable: true, configurable: true, writable: true, value }) : obj[key] = value;
var __spreadValues = (a2, b) => {
  for (var prop in b || (b = {}))
    if (__hasOwnProp.call(b, prop))
      __defNormalProp(a2, prop, b[prop]);
  if (__getOwnPropSymbols)
    for (var prop of __getOwnPropSymbols(b)) {
      if (__propIsEnum.call(b, prop))
        __defNormalProp(a2, prop, b[prop]);
    }
  return a2;
};
var __spreadProps = (a2, b) => __defProps(a2, __getOwnPropDescs(b));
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
import { d as Ae, q as _, v as w, y as ce, J as Le, A as Oe, L as He, aO as Ke, r as v, j as Qe, o as r, c as f, b as s, i as a, Q as F, R as A, h, aQ as je, e as k, g as u, f as c, U as o, V as C, w as We, a4 as qe, aA as pe, __tla as __tla_0 } from "./index-BcuqSTbG.js";
import { R as Ee, P as Je, __tla as __tla_1 } from "./refresh-CoCVpmvB.js";
import { u as L, __tla as __tla_2 } from "./hooks-CTm_qQ5H.js";
import { a as Ge, __tla as __tla_3 } from "./service-D51CG3Ye.js";
import { g as Xe, a as Ye, r as Ze, b as ea, i as M, c as aa, d as ve, e as fe, __tla as __tla_4 } from "./upgrade-bZB2nch3.js";
import { _ as ta, __tla as __tla_5 } from "./UpgradeDrawer.vue_vue_type_script_setup_true_lang-Lobpg4gL.js";
import { _ as la, __tla as __tla_6 } from "./BackupRollbackDrawer.vue_vue_type_script_setup_true_lang-B4TQMh47.js";
import { _ as sa, __tla as __tla_7 } from "./ConfigDrawer.vue_vue_type_script_setup_true_lang-nzI8akbS.js";
import "./sortable.esm-DI2ApVGn.js";
import { __tla as __tla_8 } from "./epTheme-DhxRwJLO.js";
import { __tla as __tla_9 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-_vzUnGHL.js";
import { __tla as __tla_10 } from "./config-DFZwm2OB.js";
import { __tla as __tla_11 } from "./ConfigDiffDialog-Db7RH2cR.js";
let Ea;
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
  })(),
  (() => {
    try {
      return __tla_4;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_5;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_6;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_7;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_8;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_9;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_10;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_11;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let ia, oa, na, ra, ua, da, ca, pa, va, fa, ma, _a, ya, ga, ha, ka, ba, xa, wa, Ca, Sa, Ra, Ta, Na, Pa, Va, Fa, Ma, za;
  ia = {
    class: "main"
  };
  oa = {
    class: "font-mono font-medium"
  };
  na = {
    key: 1,
    class: "text-gray-400"
  };
  ra = [
    "title"
  ];
  ua = {
    class: "text-[11px] text-gray-400"
  };
  da = {
    key: 0,
    class: "inline-block w-1.5 h-1.5 rounded-full bg-white animate-pulse mr-1 align-middle"
  };
  ca = {
    key: 1,
    class: "text-gray-400"
  };
  pa = {
    key: 1,
    class: "text-gray-400"
  };
  va = {
    class: "text-xs"
  };
  fa = {
    class: "flex items-center gap-2"
  };
  ma = {
    class: "flex flex-col gap-4 min-h-[240px]"
  };
  _a = {
    key: 0,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-2.5"
  };
  ya = {
    class: "flex flex-wrap items-center justify-between gap-2 text-xs"
  };
  ga = {
    class: "flex flex-wrap items-center gap-2"
  };
  ha = {
    class: "font-medium"
  };
  ka = {
    key: 0,
    class: "text-blue-500 font-normal ml-1"
  };
  ba = {
    class: "font-mono font-medium"
  };
  xa = {
    class: "font-mono text-xs break-all"
  };
  wa = {
    class: "font-mono text-xs break-all"
  };
  Ca = c("div", {
    class: "text-sm font-medium mb-2"
  }, "\u6267\u884C\u6B65\u9AA4\u65F6\u95F4\u8F74", -1);
  Sa = {
    class: "text-xs font-medium"
  };
  Ra = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  Ta = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  Na = {
    class: "text-sm font-medium mb-2"
  };
  Pa = {
    class: "font-mono text-xs"
  };
  Va = {
    key: 0,
    class: "flex items-center justify-between gap-2"
  };
  Fa = {
    class: "font-mono text-xs text-blue-600 truncate"
  };
  Ma = {
    key: 1,
    class: "text-gray-400"
  };
  za = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  Ea = Ae({
    name: "KeeperUpgrades",
    __name: "index",
    setup(Da) {
      const E = _(), z = _(false), x = _([]), J = _([]), T = _(false), O = _(false), i = _(null), m = _(null), H = _(false);
      let D = null, B = false;
      const U = _(false), G = _(null), K = _(false), X = _(null), Q = _(false), Y = _(null), Z = w(() => {
        var _a2, _b, _c, _d;
        if ((_a2 = m.value) == null ? void 0 : _a2.deployMode) return m.value.deployMode;
        const e = (_b = i.value) == null ? void 0 : _b.serviceId;
        return (_d = (_c = x.value.find((t) => t.id === e)) == null ? void 0 : _c.deployMode) != null ? _d : "WindowsService";
      }), ee = w(() => {
        var _a2, _b, _c, _d;
        if ((_a2 = m.value) == null ? void 0 : _a2.healthCheckType) return m.value.healthCheckType;
        const e = (_b = i.value) == null ? void 0 : _b.serviceId;
        return (_d = (_c = x.value.find((t) => t.id === e)) == null ? void 0 : _c.healthCheckType) != null ? _d : "None";
      }), ae = w(() => {
        var _a2, _b, _c, _d;
        return (_d = (_c = (_a2 = m.value) == null ? void 0 : _a2.steps) != null ? _c : (_b = i.value) == null ? void 0 : _b.steps) != null ? _d : [];
      }), me = w(() => {
        var _a2, _b, _c, _d;
        return (_d = (_c = (_a2 = m.value) == null ? void 0 : _a2.operationType) != null ? _c : (_b = i.value) == null ? void 0 : _b.operationType) != null ? _d : "Upgrade";
      }), te = w(() => Xe(Z.value, me.value, ee.value, ae.value)), le = w(() => Ye(Z.value, ee.value, ae.value)), _e = w(() => {
        var _a2;
        return Ze((_a2 = m.value) != null ? _a2 : i.value, te.value);
      }), ye = w(() => {
        var _a2, _b, _c;
        return ea((_c = (_a2 = m.value) == null ? void 0 : _a2.status) != null ? _c : (_b = i.value) == null ? void 0 : _b.status);
      }), p = ce({
        serviceId: "",
        operationType: "",
        status: "",
        keyword: "",
        skipCount: 1,
        maxResultCount: 15
      }), N = ce({
        total: 0,
        pageSize: 15,
        currentPage: 1,
        background: true
      }), I = {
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
          label: "\u6210\u529F",
          type: "success"
        },
        Failed: {
          label: "\u5931\u8D25",
          type: "danger"
        },
        RolledBack: {
          label: "\u5DF2\u81EA\u52A8\u56DE\u6EDA",
          type: "warning"
        }
      }, ge = [
        {
          label: "\u6210\u529F",
          value: "Succeeded"
        },
        {
          label: "\u5DF2\u81EA\u52A8\u56DE\u6EDA",
          value: "RolledBack"
        },
        {
          label: "\u5931\u8D25",
          value: "Failed"
        },
        {
          label: "\u51C6\u5907\u4E2D",
          value: "Pending"
        },
        {
          label: "\u505C\u670D\u4E2D",
          value: "Stopping"
        },
        {
          label: "\u5907\u4EFD\u4E2D",
          value: "BackingUp"
        },
        {
          label: "\u90E8\u7F72\u4E2D",
          value: "Deploying"
        },
        {
          label: "\u542F\u52A8\u4E2D",
          value: "Starting"
        },
        {
          label: "\u5065\u5EB7\u68C0\u67E5\u4E2D",
          value: "HealthChecking"
        }
      ], he = [
        {
          label: "\u6267\u884C\u65F6\u95F4",
          prop: "startedAt",
          width: 168
        },
        {
          label: "\u670D\u52A1\u540D",
          prop: "serviceName",
          minWidth: 140,
          slot: "serviceName"
        },
        {
          label: "\u64CD\u4F5C\u7C7B\u578B",
          prop: "operationType",
          width: 96,
          slot: "operationType"
        },
        {
          label: "\u76EE\u6807\u7248\u672C",
          prop: "targetVersion",
          width: 110,
          slot: "targetVersion"
        },
        {
          label: "\u5347\u7EA7\u5305 / \u5927\u5C0F",
          prop: "packageFileName",
          minWidth: 200,
          slot: "packageInfo"
        },
        {
          label: "\u72B6\u6001",
          prop: "status",
          width: 110,
          slot: "status"
        },
        {
          label: "\u8DF3\u8FC7\u4FDD\u7559\u6570",
          prop: "skippedFileCount",
          width: 100,
          slot: "skippedCount"
        },
        {
          label: "\u81EA\u52A8\u56DE\u6EDA",
          prop: "autoRolledBack",
          width: 95,
          slot: "autoRolledBack"
        },
        {
          label: "\u8017\u65F6",
          prop: "durationMs",
          width: 95,
          slot: "durationMs"
        },
        {
          label: "\u64CD\u4F5C\u4EBA",
          prop: "operatorName",
          width: 100
        },
        {
          label: "\u64CD\u4F5C",
          fixed: "right",
          width: 170,
          slot: "operation"
        }
      ];
      function se(e) {
        return !e || e <= 0 ? "-" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function j(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function ie(e) {
        return e === "PreservedAndSavedAsNew" ? {
          label: "\u5DF2\u4FDD\u7559\u5E76\u53E6\u5B58 .new",
          type: "warning"
        } : e === "PreservedSkipped" ? {
          label: "\u5DF2\u8DF3\u8FC7\u4FDD\u62A4\u73B0\u7F51",
          type: "info"
        } : e === "CreatedMissingPreserved" ? {
          label: "\u73B0\u7F51\u7F3A\u5931\u5DF2\u8865\u5EFA",
          type: "success"
        } : {
          label: e,
          type: "primary"
        };
      }
      function oe() {
        return __async(this, null, function* () {
          try {
            const e = yield Ge({
              skipCount: 1,
              maxResultCount: 200
            });
            x.value = e.data.items || [];
          } catch (e) {
          }
        });
      }
      function b() {
        return __async(this, null, function* () {
          z.value = true;
          try {
            const e = __spreadValues({}, qe(p));
            e.serviceId || delete e.serviceId, e.operationType || delete e.operationType, e.status || delete e.status, e.keyword || delete e.keyword;
            const t = yield aa(e);
            J.value = t.data.items || [], N.total = t.data.totalCount || 0;
          } catch (e) {
          } finally {
            z.value = false;
          }
        });
      }
      function ke() {
        var _a2;
        (_a2 = E.value) == null ? void 0 : _a2.resetFields(), p.serviceId = "", p.operationType = "", p.status = "", p.keyword = "", p.skipCount = 1, N.currentPage = 1, b();
      }
      function be(e) {
        p.maxResultCount = e, N.pageSize = e, b();
      }
      function xe(e) {
        p.skipCount = e, N.currentPage = e, b();
      }
      function R() {
        D !== null && (clearInterval(D), D = null), H.value = false, B = false;
      }
      function ne(e) {
        return __async(this, null, function* () {
          var _a2;
          if (!(B || !e)) {
            B = true;
            try {
              const d = (yield fe(e)).data;
              if (m.value = d, i.value && i.value.id === e && (i.value = __spreadProps(__spreadValues({}, i.value), {
                status: d.status,
                backupPath: (_a2 = d.backupPath) != null ? _a2 : i.value.backupPath,
                autoRolledBack: d.autoRolledBack,
                errorMessage: d.errorMessage,
                durationMs: d.durationMs,
                finishedAt: d.finishedAt,
                steps: d.steps,
                skippedFiles: d.skippedFiles,
                skippedFileCount: d.skippedFiles.length
              })), d.isTerminal) {
                R();
                try {
                  const P = yield ve(e);
                  i.value = P.data;
                } catch (e2) {
                }
                b();
              }
            } catch (e2) {
            } finally {
              B = false;
            }
          }
        });
      }
      function we(e) {
        R(), H.value = true, ne(e), D = setInterval(() => {
          ne(e);
        }, 1e3);
      }
      function Ce(e) {
        return __async(this, null, function* () {
          R(), T.value = true, O.value = true, i.value = null, m.value = null;
          try {
            const t = yield ve(e.id);
            if (i.value = t.data, !M(t.data.status)) we(e.id);
            else try {
              const d = yield fe(e.id);
              m.value = d.data;
            } catch (e2) {
            }
          } catch (e2) {
          } finally {
            O.value = false;
          }
        });
      }
      function re(e) {
        var _a2;
        const t = e || p.serviceId;
        return t ? (_a2 = x.value.find((d) => d.id === t)) != null ? _a2 : null : x.value.length === 1 ? x.value[0] : null;
      }
      function Se(e) {
        const t = re(e);
        if (!t) {
          pe("\u8BF7\u5148\u5728\u7B5B\u9009\u680F\u4E2D\u9009\u62E9\u4E00\u4E2A\u6258\u7BA1\u670D\u52A1", {
            type: "warning"
          });
          return;
        }
        G.value = {
          id: t.id,
          serviceName: t.serviceName,
          deployMode: t.deployMode,
          displayName: t.displayName,
          currentVersion: t.currentVersion,
          preservePatterns: t.preservePatterns,
          autoRollbackOnFail: t.autoRollbackOnFail,
          stopTimeoutSeconds: t.stopTimeoutSeconds,
          healthCheckSeconds: t.healthCheckSeconds,
          healthCheckType: t.healthCheckType
        }, U.value = true;
      }
      function ue(e) {
        const t = re(e);
        if (!t) {
          pe("\u8BF7\u5148\u5728\u7B5B\u9009\u680F\u4E2D\u9009\u62E9\u4E00\u4E2A\u6258\u7BA1\u670D\u52A1", {
            type: "warning"
          });
          return;
        }
        X.value = {
          id: t.id,
          serviceName: t.serviceName,
          deployMode: t.deployMode,
          displayName: t.displayName,
          currentVersion: t.currentVersion,
          healthCheckType: t.healthCheckType,
          healthCheckSeconds: t.healthCheckSeconds
        }, K.value = true;
      }
      function de(e) {
        var _a2;
        const t = x.value.find((d) => d.id === e.serviceId);
        U.value = false, T.value = false, Y.value = {
          id: e.serviceId,
          serviceName: (t == null ? void 0 : t.serviceName) || ((_a2 = i.value) == null ? void 0 : _a2.serviceName) || "",
          deployMode: t == null ? void 0 : t.deployMode,
          displayName: t == null ? void 0 : t.displayName,
          initialFilePath: e.relativePath,
          autoDiffNew: true
        }, Q.value = true;
      }
      function W() {
        oe(), b();
      }
      return Le(T, (e) => {
        e || R();
      }), Oe(() => {
        oe(), b();
      }), He(() => {
        R();
      }), Ke(() => {
        R();
      }), (e, t) => {
        const d = v("el-option"), P = v("el-select"), V = v("el-form-item"), Re = v("el-input"), S = v("el-button"), Te = v("el-form"), y = v("el-tag"), Ne = v("pure-table"), Pe = v("el-step"), Ve = v("el-steps"), g = v("el-descriptions-item"), Fe = v("el-descriptions"), Me = v("el-alert"), ze = v("el-timeline-item"), De = v("el-timeline"), q = v("el-table-column"), Be = v("el-table"), Ue = v("el-drawer"), Ie = Qe("loading");
        return r(), f("div", ia, [
          s(Te, {
            ref_key: "searchFormRef",
            ref: E,
            inline: true,
            model: p,
            class: "search-form bg-bg_color w-[99/100] pl-6 pt-[12px] overflow-auto"
          }, {
            default: a(() => [
              s(V, {
                label: "\u6258\u7BA1\u670D\u52A1",
                prop: "serviceId"
              }, {
                default: a(() => [
                  s(P, {
                    modelValue: p.serviceId,
                    "onUpdate:modelValue": t[0] || (t[0] = (l) => p.serviceId = l),
                    placeholder: "\u5168\u90E8\u670D\u52A1",
                    clearable: "",
                    filterable: "",
                    class: "!w-[200px]"
                  }, {
                    default: a(() => [
                      (r(true), f(F, null, A(x.value, (l) => (r(), h(d, {
                        key: l.id,
                        label: `${l.serviceName} (${l.displayName})`,
                        value: l.id
                      }, null, 8, [
                        "label",
                        "value"
                      ]))), 128))
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              s(V, {
                label: "\u64CD\u4F5C\u7C7B\u578B",
                prop: "operationType"
              }, {
                default: a(() => [
                  s(P, {
                    modelValue: p.operationType,
                    "onUpdate:modelValue": t[1] || (t[1] = (l) => p.operationType = l),
                    placeholder: "\u5168\u90E8\u7C7B\u578B",
                    clearable: "",
                    class: "!w-[120px]"
                  }, {
                    default: a(() => [
                      s(d, {
                        label: "\u5B89\u5168\u5347\u7EA7",
                        value: "Upgrade"
                      }),
                      s(d, {
                        label: "\u5907\u4EFD\u56DE\u6EDA",
                        value: "Rollback"
                      })
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              s(V, {
                label: "\u72B6\u6001",
                prop: "status"
              }, {
                default: a(() => [
                  s(P, {
                    modelValue: p.status,
                    "onUpdate:modelValue": t[2] || (t[2] = (l) => p.status = l),
                    placeholder: "\u5168\u90E8\u72B6\u6001",
                    clearable: "",
                    class: "!w-[130px]"
                  }, {
                    default: a(() => [
                      (r(), f(F, null, A(ge, (l) => s(d, {
                        key: l.value,
                        label: l.label,
                        value: l.value
                      }, null, 8, [
                        "label",
                        "value"
                      ])), 64))
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              s(V, {
                label: "\u5173\u952E\u8BCD",
                prop: "keyword"
              }, {
                default: a(() => [
                  s(Re, {
                    modelValue: p.keyword,
                    "onUpdate:modelValue": t[3] || (t[3] = (l) => p.keyword = l),
                    placeholder: "\u670D\u52A1\u540D / \u5305\u540D / \u7248\u672C / \u64CD\u4F5C\u4EBA",
                    clearable: "",
                    class: "!w-[220px]",
                    onKeyup: je(b, [
                      "enter"
                    ])
                  }, null, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              s(V, null, {
                default: a(() => [
                  s(S, {
                    type: "primary",
                    icon: k(L)("ri:search-line"),
                    loading: z.value,
                    onClick: b
                  }, {
                    default: a(() => [
                      u(" \u641C\u7D22 ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon",
                    "loading"
                  ]),
                  s(S, {
                    icon: k(L)(k(Ee)),
                    onClick: ke
                  }, {
                    default: a(() => [
                      u(" \u91CD\u7F6E ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon"
                  ])
                ]),
                _: 1
              })
            ]),
            _: 1
          }, 8, [
            "model"
          ]),
          s(k(Je), {
            title: "\u5347\u7EA7\u4E0E\u56DE\u6EDA\u4E2D\u5FC3",
            columns: he,
            onRefresh: b
          }, {
            buttons: a(() => [
              s(S, {
                type: "primary",
                icon: k(L)("ri:upload-cloud-2-line"),
                onClick: t[4] || (t[4] = (l) => Se())
              }, {
                default: a(() => [
                  u(" \u53D1\u8D77\u5B89\u5168\u5347\u7EA7 ")
                ]),
                _: 1
              }, 8, [
                "icon"
              ]),
              s(S, {
                type: "warning",
                icon: k(L)("ri:history-line"),
                onClick: t[5] || (t[5] = (l) => ue())
              }, {
                default: a(() => [
                  u(" \u5386\u53F2\u5907\u4EFD\u56DE\u6EDA ")
                ]),
                _: 1
              }, 8, [
                "icon"
              ])
            ]),
            default: a(({ size: l, dynamicColumns: $ }) => [
              s(Ne, {
                "row-key": "id",
                adaptive: "",
                adaptiveConfig: {
                  offsetBottom: 108
                },
                "align-whole": "left",
                "table-layout": "auto",
                loading: z.value,
                size: l,
                data: J.value,
                columns: $,
                pagination: N,
                paginationSmall: l === "small",
                "header-cell-style": {
                  background: "var(--el-fill-color-light)",
                  color: "var(--el-text-color-primary)"
                },
                onPageSizeChange: be,
                onPageCurrentChange: xe
              }, {
                serviceName: a(({ row: n }) => [
                  c("span", oa, o(n.serviceName), 1)
                ]),
                operationType: a(({ row: n }) => [
                  s(y, {
                    type: n.operationType === "Rollback" ? "warning" : "primary",
                    size: "small",
                    effect: "light"
                  }, {
                    default: a(() => [
                      u(o(n.operationType === "Rollback" ? "\u5907\u4EFD\u56DE\u6EDA" : "\u5B89\u5168\u5347\u7EA7"), 1)
                    ]),
                    _: 2
                  }, 1032, [
                    "type"
                  ])
                ]),
                targetVersion: a(({ row: n }) => [
                  n.targetVersion ? (r(), h(y, {
                    key: 0,
                    size: "small",
                    effect: "plain"
                  }, {
                    default: a(() => [
                      u(o(n.targetVersion), 1)
                    ]),
                    _: 2
                  }, 1024)) : (r(), f("span", na, "-"))
                ]),
                packageInfo: a(({ row: n }) => [
                  c("div", {
                    class: "truncate",
                    title: n.packageFileName || "-"
                  }, o(n.packageFileName || "-"), 9, ra),
                  c("div", ua, o(se(n.packageSizeBytes)), 1)
                ]),
                status: a(({ row: n }) => {
                  var _a2, _b;
                  return [
                    s(y, {
                      type: (_b = (_a2 = I[n.status]) == null ? void 0 : _a2.type) != null ? _b : "info",
                      effect: k(M)(n.status) ? "light" : "dark",
                      size: "small"
                    }, {
                      default: a(() => {
                        var _a3, _b2;
                        return [
                          k(M)(n.status) ? C("", true) : (r(), f("span", da)),
                          u(" " + o((_b2 = (_a3 = I[n.status]) == null ? void 0 : _a3.label) != null ? _b2 : n.status), 1)
                        ];
                      }),
                      _: 2
                    }, 1032, [
                      "type",
                      "effect"
                    ])
                  ];
                }),
                skippedCount: a(({ row: n }) => [
                  n.skippedFileCount > 0 ? (r(), h(y, {
                    key: 0,
                    size: "small",
                    type: "warning",
                    effect: "plain"
                  }, {
                    default: a(() => [
                      u(o(n.skippedFileCount) + " \u9879 ", 1)
                    ]),
                    _: 2
                  }, 1024)) : (r(), f("span", ca, "0"))
                ]),
                autoRolledBack: a(({ row: n }) => [
                  n.autoRolledBack ? (r(), h(y, {
                    key: 0,
                    size: "small",
                    type: "warning"
                  }, {
                    default: a(() => [
                      u(" \u662F ")
                    ]),
                    _: 1
                  })) : (r(), f("span", pa, "\u5426"))
                ]),
                durationMs: a(({ row: n }) => [
                  c("span", va, o(j(n.durationMs)), 1)
                ]),
                operation: a(({ row: n }) => [
                  c("div", fa, [
                    s(S, {
                      link: "",
                      type: k(M)(n.status) ? "primary" : "success",
                      size: "small",
                      onClick: ($e) => Ce(n)
                    }, {
                      default: a(() => [
                        u(o(k(M)(n.status) ? "\u67E5\u770B\u660E\u7EC6" : "\u67E5\u770B\u5B9E\u65F6\u8FDB\u5EA6"), 1)
                      ]),
                      _: 2
                    }, 1032, [
                      "type",
                      "onClick"
                    ]),
                    s(S, {
                      link: "",
                      type: "warning",
                      size: "small",
                      onClick: ($e) => ue(n.serviceId)
                    }, {
                      default: a(() => [
                        u(" \u56DE\u6EDA\u5907\u4EFD ")
                      ]),
                      _: 2
                    }, 1032, [
                      "onClick"
                    ])
                  ])
                ]),
                _: 2
              }, 1032, [
                "loading",
                "size",
                "data",
                "columns",
                "pagination",
                "paginationSmall"
              ])
            ]),
            _: 1
          }),
          s(Ue, {
            modelValue: T.value,
            "onUpdate:modelValue": t[6] || (t[6] = (l) => T.value = l),
            title: "\u5347\u7EA7 / \u56DE\u6EDA\u6267\u884C\u660E\u7EC6",
            size: "760px",
            "destroy-on-close": ""
          }, {
            default: a(() => [
              We((r(), f("div", ma, [
                i.value ? (r(), f(F, {
                  key: 0
                }, [
                  m.value ? (r(), f("div", _a, [
                    c("div", ya, [
                      c("div", ga, [
                        c("span", ha, [
                          u(" \u6267\u884C\u9636\u6BB5\u8FDB\u5EA6 "),
                          H.value ? (r(), f("span", ka, " \uFF08\u6BCF 1 \u79D2\u81EA\u52A8\u5237\u65B0\uFF0C\u62B5\u8FBE\u7EC8\u6001\u81EA\u52A8\u505C\u6B62\uFF09 ")) : C("", true)
                        ]),
                        le.value ? (r(), h(y, {
                          key: 0,
                          size: "small",
                          type: "info",
                          effect: "plain"
                        }, {
                          default: a(() => [
                            u(o(le.value), 1)
                          ]),
                          _: 1
                        })) : C("", true)
                      ]),
                      m.value.status === "HealthChecking" && m.value.healthCheckRemainingSeconds != null ? (r(), h(y, {
                        key: 0,
                        type: "warning",
                        effect: "dark",
                        size: "small"
                      }, {
                        default: a(() => [
                          u(" \u5065\u5EB7\u89C2\u5BDF\u5012\u8BA1\u65F6\uFF1A" + o(m.value.healthCheckRemainingSeconds) + "s / " + o(m.value.healthCheckSeconds) + "s ", 1)
                        ]),
                        _: 1
                      })) : C("", true)
                    ]),
                    s(Ve, {
                      active: _e.value,
                      "process-status": ye.value,
                      "finish-status": "success",
                      "align-center": "",
                      simple: ""
                    }, {
                      default: a(() => [
                        (r(true), f(F, null, A(te.value, (l) => (r(), h(Pe, {
                          key: l.key,
                          title: l.title
                        }, null, 8, [
                          "title"
                        ]))), 128))
                      ]),
                      _: 1
                    }, 8, [
                      "active",
                      "process-status"
                    ])
                  ])) : C("", true),
                  s(Fe, {
                    column: 2,
                    border: "",
                    size: "small"
                  }, {
                    default: a(() => [
                      s(g, {
                        label: "\u670D\u52A1\u540D"
                      }, {
                        default: a(() => [
                          c("span", ba, o(i.value.serviceName), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u64CD\u4F5C\u7C7B\u578B"
                      }, {
                        default: a(() => [
                          s(y, {
                            type: i.value.operationType === "Rollback" ? "warning" : "primary",
                            size: "small"
                          }, {
                            default: a(() => [
                              u(o(i.value.operationType === "Rollback" ? "\u5907\u4EFD\u56DE\u6EDA" : "\u5B89\u5168\u5347\u7EA7"), 1)
                            ]),
                            _: 1
                          }, 8, [
                            "type"
                          ])
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u6267\u884C\u72B6\u6001"
                      }, {
                        default: a(() => {
                          var _a2, _b;
                          return [
                            s(y, {
                              type: (_b = (_a2 = I[i.value.status]) == null ? void 0 : _a2.type) != null ? _b : "info",
                              size: "small"
                            }, {
                              default: a(() => {
                                var _a3, _b2;
                                return [
                                  u(o((_b2 = (_a3 = I[i.value.status]) == null ? void 0 : _a3.label) != null ? _b2 : i.value.status), 1)
                                ];
                              }),
                              _: 1
                            }, 8, [
                              "type"
                            ]),
                            i.value.autoRolledBack ? (r(), h(y, {
                              key: 0,
                              size: "small",
                              type: "warning",
                              class: "ml-1.5"
                            }, {
                              default: a(() => [
                                u(" \u81EA\u52A8\u56DE\u6EDA\u5DF2\u6062\u590D ")
                              ]),
                              _: 1
                            })) : C("", true)
                          ];
                        }),
                        _: 1
                      }),
                      s(g, {
                        label: "\u76EE\u6807\u7248\u672C"
                      }, {
                        default: a(() => [
                          u(o(i.value.targetVersion || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u5347\u7EA7\u5305\u540D\u79F0"
                      }, {
                        default: a(() => [
                          u(o(i.value.packageFileName || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u5347\u7EA7\u5305\u5927\u5C0F"
                      }, {
                        default: a(() => [
                          u(o(se(i.value.packageSizeBytes)), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u5F00\u59CB\u65F6\u95F4"
                      }, {
                        default: a(() => [
                          u(o(i.value.startedAt), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u7ED3\u675F\u65F6\u95F4 / \u8017\u65F6"
                      }, {
                        default: a(() => [
                          u(o(i.value.finishedAt || "-") + "\uFF08" + o(j(i.value.durationMs)) + "\uFF09 ", 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u64CD\u4F5C\u4EBA"
                      }, {
                        default: a(() => [
                          u(o(i.value.operatorName || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u8DF3\u8FC7\u4FDD\u7559\u6587\u4EF6\u6570"
                      }, {
                        default: a(() => [
                          u(o(i.value.skippedFiles.length) + " \u9879 ", 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "SHA256",
                        span: 2
                      }, {
                        default: a(() => [
                          c("code", xa, o(i.value.packageSha256 || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u5907\u4EFD\u76EE\u5F55\u8DEF\u5F84",
                        span: 2
                      }, {
                        default: a(() => [
                          c("code", wa, o(i.value.backupPath || "-"), 1)
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  i.value.errorMessage ? (r(), h(Me, {
                    key: 1,
                    type: i.value.autoRolledBack ? "warning" : "error",
                    "show-icon": "",
                    closable: false,
                    title: "\u9519\u8BEF / \u56DE\u6EDA\u539F\u56E0",
                    description: i.value.errorMessage
                  }, null, 8, [
                    "type",
                    "description"
                  ])) : C("", true),
                  c("div", null, [
                    Ca,
                    i.value.steps.length > 0 ? (r(), h(De, {
                      key: 0
                    }, {
                      default: a(() => [
                        (r(true), f(F, null, A(i.value.steps, (l, $) => (r(), h(ze, {
                          key: $,
                          type: l.isCompleted === false ? "primary" : l.isSuccess ? "success" : "danger",
                          timestamp: `${l.startedAt}${l.finishedAt ? ` ~ ${l.finishedAt}` : " (\u6267\u884C\u4E2D)"} \xB7 ${j(l.durationMs)}`
                        }, {
                          default: a(() => [
                            c("div", Sa, [
                              c("span", null, o(l.stepName), 1),
                              s(y, {
                                size: "small",
                                effect: "plain",
                                class: "ml-1.5"
                              }, {
                                default: a(() => [
                                  u(o(l.stage), 1)
                                ]),
                                _: 2
                              }, 1024)
                            ]),
                            c("div", Ra, o(l.message), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type",
                          "timestamp"
                        ]))), 128))
                      ]),
                      _: 1
                    })) : (r(), f("div", Ta, "\u6682\u65E0\u6B65\u9AA4\u8BB0\u5F55"))
                  ]),
                  c("div", null, [
                    c("div", Na, " \u4FDD\u7559\u767D\u540D\u5355\u8DF3\u8FC7\u4E0E .new \u5BF9\u6BD4\u6E05\u5355\uFF08\u5171 " + o(i.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    i.value.skippedFiles.length > 0 ? (r(), h(Be, {
                      key: 0,
                      data: i.value.skippedFiles,
                      border: "",
                      size: "small"
                    }, {
                      default: a(() => [
                        s(q, {
                          label: "\u73B0\u7F51\u4FDD\u7559\u6587\u4EF6",
                          prop: "relativePath",
                          "min-width": "200"
                        }, {
                          default: a(({ row: l }) => [
                            c("code", Pa, o(l.relativePath), 1)
                          ]),
                          _: 1
                        }),
                        s(q, {
                          label: "\u5904\u7406\u52A8\u4F5C",
                          width: "165"
                        }, {
                          default: a(({ row: l }) => [
                            s(y, {
                              type: ie(l.action).type,
                              size: "small"
                            }, {
                              default: a(() => [
                                u(o(ie(l.action).label), 1)
                              ]),
                              _: 2
                            }, 1032, [
                              "type"
                            ])
                          ]),
                          _: 1
                        }),
                        s(q, {
                          label: ".new \u53C2\u8003\u6587\u4EF6\u8DEF\u5F84",
                          prop: "newFileRelativePath",
                          "min-width": "200"
                        }, {
                          default: a(({ row: l }) => [
                            l.newFileRelativePath ? (r(), f("div", Va, [
                              c("code", Fa, o(l.newFileRelativePath), 1),
                              s(S, {
                                link: "",
                                type: "primary",
                                size: "small",
                                onClick: ($) => de({
                                  serviceId: i.value.serviceId,
                                  relativePath: l.relativePath
                                })
                              }, {
                                default: a(() => [
                                  u(" \u5BF9\u6BD4 .new ")
                                ]),
                                _: 2
                              }, 1032, [
                                "onClick"
                              ])
                            ])) : (r(), f("span", Ma, "-"))
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "data"
                    ])) : (r(), f("div", za, " \u672C\u6B21\u6267\u884C\u672A\u89E6\u53D1\u4FDD\u7559\u6587\u4EF6\u8DF3\u8FC7\u6216 .new \u53E6\u5B58\u3002 "))
                  ])
                ], 64)) : C("", true)
              ])), [
                [
                  Ie,
                  O.value
                ]
              ])
            ]),
            _: 1
          }, 8, [
            "modelValue"
          ]),
          s(ta, {
            visible: U.value,
            "onUpdate:visible": t[7] || (t[7] = (l) => U.value = l),
            service: G.value,
            onCompleted: W,
            onOpenConfigDiff: de
          }, null, 8, [
            "visible",
            "service"
          ]),
          s(la, {
            visible: K.value,
            "onUpdate:visible": t[8] || (t[8] = (l) => K.value = l),
            service: X.value,
            onCompleted: W
          }, null, 8, [
            "visible",
            "service"
          ]),
          s(sa, {
            visible: Q.value,
            "onUpdate:visible": t[9] || (t[9] = (l) => Q.value = l),
            service: Y.value,
            onRestarted: W
          }, null, 8, [
            "visible",
            "service"
          ])
        ]);
      };
    }
  });
}));
export {
  __tla,
  Ea as default
};
