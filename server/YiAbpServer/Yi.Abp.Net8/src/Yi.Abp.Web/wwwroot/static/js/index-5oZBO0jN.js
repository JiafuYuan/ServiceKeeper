var __defProp = Object.defineProperty;
var __defProps = Object.defineProperties;
var __getOwnPropDescs = Object.getOwnPropertyDescriptors;
var __getOwnPropSymbols = Object.getOwnPropertySymbols;
var __hasOwnProp = Object.prototype.hasOwnProperty;
var __propIsEnum = Object.prototype.propertyIsEnumerable;
var __defNormalProp = (obj, key, value) => key in obj ? __defProp(obj, key, { enumerable: true, configurable: true, writable: true, value }) : obj[key] = value;
var __spreadValues = (a, b2) => {
  for (var prop in b2 || (b2 = {}))
    if (__hasOwnProp.call(b2, prop))
      __defNormalProp(a, prop, b2[prop]);
  if (__getOwnPropSymbols)
    for (var prop of __getOwnPropSymbols(b2)) {
      if (__propIsEnum.call(b2, prop))
        __defNormalProp(a, prop, b2[prop]);
    }
  return a;
};
var __spreadProps = (a, b2) => __defProps(a, __getOwnPropDescs(b2));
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
    var step = (x2) => x2.done ? resolve(x2.value) : Promise.resolve(x2.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as Ie, q as m, v as R, y as ue, J as $e, A as Ae, L as Le, aO as Oe, r as v, j as He, o as r, c as f, b as s, i as t, Q as T, R as A, h as k, aQ as Ke, e as b, g as u, f as c, U as o, V as x, w as Qe, a4 as je, aA as de, __tla as __tla_0 } from "./index-D2_i-WLu.js";
import { R as We, P as qe, __tla as __tla_1 } from "./refresh-Yr71EIep.js";
import { u as L, __tla as __tla_2 } from "./hooks-ne6GPRRR.js";
import { a as Ee, __tla as __tla_3 } from "./service-CBSR1eQB.js";
import { g as Je, a as Ge, r as Xe, b as Ye, i as M, c as Ze, d as ce, e as pe, __tla as __tla_4 } from "./upgrade-CRYYGMbR.js";
import { _ as et, __tla as __tla_5 } from "./UpgradeDrawer.vue_vue_type_script_setup_true_lang-5cvrrjoL.js";
import { _ as tt, __tla as __tla_6 } from "./BackupRollbackDrawer.vue_vue_type_script_setup_true_lang-Ce8NUxgd.js";
import { _ as at, __tla as __tla_7 } from "./ConfigDrawer.vue_vue_type_script_setup_true_lang-CT1eXRpd.js";
import "./sortable.esm-DI2ApVGn.js";
import { __tla as __tla_8 } from "./epTheme-lSwmec_1.js";
import { __tla as __tla_9 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-BtpubctL.js";
import { __tla as __tla_10 } from "./config-B_kxlO6J.js";
import { __tla as __tla_11 } from "./ConfigDiffDialog-9p5In9fA.js";
let Wt;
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
  let lt, st, it, ot, nt, rt, ut, dt, ct, pt, vt, ft, mt, _t, gt, yt, kt, bt, ht, xt, wt, Ct, St, Rt, Pt, Nt, Vt, Ft, Tt;
  lt = {
    class: "main"
  };
  st = {
    class: "font-mono font-medium"
  };
  it = {
    key: 1,
    class: "text-gray-400"
  };
  ot = [
    "title"
  ];
  nt = {
    class: "text-[11px] text-gray-400"
  };
  rt = {
    key: 0,
    class: "inline-block w-1.5 h-1.5 rounded-full bg-white animate-pulse mr-1 align-middle"
  };
  ut = {
    key: 1,
    class: "text-gray-400"
  };
  dt = {
    key: 1,
    class: "text-gray-400"
  };
  ct = {
    class: "text-xs"
  };
  pt = {
    class: "flex items-center gap-2"
  };
  vt = {
    class: "flex flex-col gap-4 min-h-[240px]"
  };
  ft = {
    key: 0,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-2.5"
  };
  mt = {
    class: "flex flex-wrap items-center justify-between gap-2 text-xs"
  };
  _t = {
    class: "flex flex-wrap items-center gap-2"
  };
  gt = {
    class: "font-medium"
  };
  yt = {
    key: 0,
    class: "text-blue-500 font-normal ml-1"
  };
  kt = {
    class: "font-mono font-medium"
  };
  bt = {
    class: "font-mono text-xs break-all"
  };
  ht = {
    class: "font-mono text-xs break-all"
  };
  xt = c("div", {
    class: "text-sm font-medium mb-2"
  }, "\u6267\u884C\u6B65\u9AA4\u65F6\u95F4\u8F74", -1);
  wt = {
    class: "text-xs font-medium"
  };
  Ct = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  St = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  Rt = {
    class: "text-sm font-medium mb-2"
  };
  Pt = {
    class: "font-mono text-xs"
  };
  Nt = {
    key: 0,
    class: "flex items-center justify-between gap-2"
  };
  Vt = {
    class: "font-mono text-xs text-blue-600 truncate"
  };
  Ft = {
    key: 1,
    class: "text-gray-400"
  };
  Tt = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  Wt = Ie({
    name: "KeeperUpgrades",
    __name: "index",
    setup(Mt) {
      const E = m(), z = m(false), w = m([]), J = m([]), P = m(false), O = m(false), i = m(null), _ = m(null), H = m(false);
      let D = null, B = false;
      const U = m(false), G = m(null), K = m(false), X = m(null), Q = m(false), Y = m(null), Z = R(() => {
        var _a, _b, _c, _d;
        if ((_a = _.value) == null ? void 0 : _a.deployMode) return _.value.deployMode;
        const e = (_b = i.value) == null ? void 0 : _b.serviceId;
        return (_d = (_c = w.value.find((a) => a.id === e)) == null ? void 0 : _c.deployMode) != null ? _d : "WindowsService";
      }), ve = R(() => {
        var _a, _b, _c, _d;
        return (_d = (_c = (_a = _.value) == null ? void 0 : _a.operationType) != null ? _c : (_b = i.value) == null ? void 0 : _b.operationType) != null ? _d : "Upgrade";
      }), ee = R(() => Je(Z.value, ve.value)), te = R(() => Ge(Z.value)), fe = R(() => Xe(_.value, ee.value)), me = R(() => {
        var _a;
        return Ye((_a = _.value) == null ? void 0 : _a.status);
      }), p = ue({
        serviceId: "",
        operationType: "",
        status: "",
        keyword: "",
        skipCount: 1,
        maxResultCount: 15
      }), N = ue({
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
      }, _e = [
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
      ], ge = [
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
      function ae(e) {
        return !e || e <= 0 ? "-" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function j(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function le(e) {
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
      function se() {
        return __async(this, null, function* () {
          try {
            const e = yield Ee({
              skipCount: 1,
              maxResultCount: 200
            });
            w.value = e.data.items || [];
          } catch (e) {
          }
        });
      }
      function h() {
        return __async(this, null, function* () {
          z.value = true;
          try {
            const e = __spreadValues({}, je(p));
            e.serviceId || delete e.serviceId, e.operationType || delete e.operationType, e.status || delete e.status, e.keyword || delete e.keyword;
            const a = yield Ze(e);
            J.value = a.data.items || [], N.total = a.data.totalCount || 0;
          } catch (e) {
          } finally {
            z.value = false;
          }
        });
      }
      function ye() {
        var _a;
        (_a = E.value) == null ? void 0 : _a.resetFields(), p.serviceId = "", p.operationType = "", p.status = "", p.keyword = "", p.skipCount = 1, N.currentPage = 1, h();
      }
      function ke(e) {
        p.maxResultCount = e, N.pageSize = e, h();
      }
      function be(e) {
        p.skipCount = e, N.currentPage = e, h();
      }
      function S() {
        D !== null && (clearInterval(D), D = null), H.value = false, B = false;
      }
      function ie(e) {
        return __async(this, null, function* () {
          var _a;
          if (!(B || !e)) {
            B = true;
            try {
              const d = (yield pe(e)).data;
              if (_.value = d, i.value && i.value.id === e && (i.value = __spreadProps(__spreadValues({}, i.value), {
                status: d.status,
                backupPath: (_a = d.backupPath) != null ? _a : i.value.backupPath,
                autoRolledBack: d.autoRolledBack,
                errorMessage: d.errorMessage,
                durationMs: d.durationMs,
                finishedAt: d.finishedAt,
                steps: d.steps,
                skippedFiles: d.skippedFiles,
                skippedFileCount: d.skippedFiles.length
              })), d.isTerminal) {
                S();
                try {
                  const V = yield ce(e);
                  i.value = V.data;
                } catch (e2) {
                }
                h();
              }
            } catch (e2) {
            } finally {
              B = false;
            }
          }
        });
      }
      function he(e) {
        S(), H.value = true, ie(e), D = setInterval(() => {
          ie(e);
        }, 1e3);
      }
      function xe(e) {
        return __async(this, null, function* () {
          S(), P.value = true, O.value = true, i.value = null, _.value = null;
          try {
            const a = yield ce(e.id);
            if (i.value = a.data, !M(a.data.status)) he(e.id);
            else try {
              const d = yield pe(e.id);
              _.value = d.data;
            } catch (e2) {
            }
          } catch (e2) {
          } finally {
            O.value = false;
          }
        });
      }
      function oe(e) {
        var _a;
        const a = e || p.serviceId;
        return a ? (_a = w.value.find((d) => d.id === a)) != null ? _a : null : w.value.length === 1 ? w.value[0] : null;
      }
      function we(e) {
        const a = oe(e);
        if (!a) {
          de("\u8BF7\u5148\u5728\u7B5B\u9009\u680F\u4E2D\u9009\u62E9\u4E00\u4E2A\u6258\u7BA1\u670D\u52A1", {
            type: "warning"
          });
          return;
        }
        G.value = {
          id: a.id,
          serviceName: a.serviceName,
          deployMode: a.deployMode,
          displayName: a.displayName,
          currentVersion: a.currentVersion,
          preservePatterns: a.preservePatterns,
          autoRollbackOnFail: a.autoRollbackOnFail,
          stopTimeoutSeconds: a.stopTimeoutSeconds,
          healthCheckSeconds: a.healthCheckSeconds
        }, U.value = true;
      }
      function ne(e) {
        const a = oe(e);
        if (!a) {
          de("\u8BF7\u5148\u5728\u7B5B\u9009\u680F\u4E2D\u9009\u62E9\u4E00\u4E2A\u6258\u7BA1\u670D\u52A1", {
            type: "warning"
          });
          return;
        }
        X.value = {
          id: a.id,
          serviceName: a.serviceName,
          deployMode: a.deployMode,
          displayName: a.displayName,
          currentVersion: a.currentVersion
        }, K.value = true;
      }
      function re(e) {
        var _a;
        const a = w.value.find((d) => d.id === e.serviceId);
        U.value = false, P.value = false, Y.value = {
          id: e.serviceId,
          serviceName: (a == null ? void 0 : a.serviceName) || ((_a = i.value) == null ? void 0 : _a.serviceName) || "",
          deployMode: a == null ? void 0 : a.deployMode,
          displayName: a == null ? void 0 : a.displayName,
          initialFilePath: e.relativePath,
          autoDiffNew: true
        }, Q.value = true;
      }
      function W() {
        se(), h();
      }
      return $e(P, (e) => {
        e || S();
      }), Ae(() => {
        se(), h();
      }), Le(() => {
        S();
      }), Oe(() => {
        S();
      }), (e, a) => {
        const d = v("el-option"), V = v("el-select"), F = v("el-form-item"), Ce = v("el-input"), C = v("el-button"), Se = v("el-form"), g = v("el-tag"), Re = v("pure-table"), Pe = v("el-step"), Ne = v("el-steps"), y = v("el-descriptions-item"), Ve = v("el-descriptions"), Fe = v("el-alert"), Te = v("el-timeline-item"), Me = v("el-timeline"), q = v("el-table-column"), ze = v("el-table"), De = v("el-drawer"), Be = He("loading");
        return r(), f("div", lt, [
          s(Se, {
            ref_key: "searchFormRef",
            ref: E,
            inline: true,
            model: p,
            class: "search-form bg-bg_color w-[99/100] pl-6 pt-[12px] overflow-auto"
          }, {
            default: t(() => [
              s(F, {
                label: "\u6258\u7BA1\u670D\u52A1",
                prop: "serviceId"
              }, {
                default: t(() => [
                  s(V, {
                    modelValue: p.serviceId,
                    "onUpdate:modelValue": a[0] || (a[0] = (l) => p.serviceId = l),
                    placeholder: "\u5168\u90E8\u670D\u52A1",
                    clearable: "",
                    filterable: "",
                    class: "!w-[200px]"
                  }, {
                    default: t(() => [
                      (r(true), f(T, null, A(w.value, (l) => (r(), k(d, {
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
              s(F, {
                label: "\u64CD\u4F5C\u7C7B\u578B",
                prop: "operationType"
              }, {
                default: t(() => [
                  s(V, {
                    modelValue: p.operationType,
                    "onUpdate:modelValue": a[1] || (a[1] = (l) => p.operationType = l),
                    placeholder: "\u5168\u90E8\u7C7B\u578B",
                    clearable: "",
                    class: "!w-[120px]"
                  }, {
                    default: t(() => [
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
              s(F, {
                label: "\u72B6\u6001",
                prop: "status"
              }, {
                default: t(() => [
                  s(V, {
                    modelValue: p.status,
                    "onUpdate:modelValue": a[2] || (a[2] = (l) => p.status = l),
                    placeholder: "\u5168\u90E8\u72B6\u6001",
                    clearable: "",
                    class: "!w-[130px]"
                  }, {
                    default: t(() => [
                      (r(), f(T, null, A(_e, (l) => s(d, {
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
              s(F, {
                label: "\u5173\u952E\u8BCD",
                prop: "keyword"
              }, {
                default: t(() => [
                  s(Ce, {
                    modelValue: p.keyword,
                    "onUpdate:modelValue": a[3] || (a[3] = (l) => p.keyword = l),
                    placeholder: "\u670D\u52A1\u540D / \u5305\u540D / \u7248\u672C / \u64CD\u4F5C\u4EBA",
                    clearable: "",
                    class: "!w-[220px]",
                    onKeyup: Ke(h, [
                      "enter"
                    ])
                  }, null, 8, [
                    "modelValue"
                  ])
                ]),
                _: 1
              }),
              s(F, null, {
                default: t(() => [
                  s(C, {
                    type: "primary",
                    icon: b(L)("ri:search-line"),
                    loading: z.value,
                    onClick: h
                  }, {
                    default: t(() => [
                      u(" \u641C\u7D22 ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon",
                    "loading"
                  ]),
                  s(C, {
                    icon: b(L)(b(We)),
                    onClick: ye
                  }, {
                    default: t(() => [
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
          s(b(qe), {
            title: "\u5347\u7EA7\u4E0E\u56DE\u6EDA\u4E2D\u5FC3",
            columns: ge,
            onRefresh: h
          }, {
            buttons: t(() => [
              s(C, {
                type: "primary",
                icon: b(L)("ri:upload-cloud-2-line"),
                onClick: a[4] || (a[4] = (l) => we())
              }, {
                default: t(() => [
                  u(" \u53D1\u8D77\u5B89\u5168\u5347\u7EA7 ")
                ]),
                _: 1
              }, 8, [
                "icon"
              ]),
              s(C, {
                type: "warning",
                icon: b(L)("ri:history-line"),
                onClick: a[5] || (a[5] = (l) => ne())
              }, {
                default: t(() => [
                  u(" \u5386\u53F2\u5907\u4EFD\u56DE\u6EDA ")
                ]),
                _: 1
              }, 8, [
                "icon"
              ])
            ]),
            default: t(({ size: l, dynamicColumns: $ }) => [
              s(Re, {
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
                onPageSizeChange: ke,
                onPageCurrentChange: be
              }, {
                serviceName: t(({ row: n }) => [
                  c("span", st, o(n.serviceName), 1)
                ]),
                operationType: t(({ row: n }) => [
                  s(g, {
                    type: n.operationType === "Rollback" ? "warning" : "primary",
                    size: "small",
                    effect: "light"
                  }, {
                    default: t(() => [
                      u(o(n.operationType === "Rollback" ? "\u5907\u4EFD\u56DE\u6EDA" : "\u5B89\u5168\u5347\u7EA7"), 1)
                    ]),
                    _: 2
                  }, 1032, [
                    "type"
                  ])
                ]),
                targetVersion: t(({ row: n }) => [
                  n.targetVersion ? (r(), k(g, {
                    key: 0,
                    size: "small",
                    effect: "plain"
                  }, {
                    default: t(() => [
                      u(o(n.targetVersion), 1)
                    ]),
                    _: 2
                  }, 1024)) : (r(), f("span", it, "-"))
                ]),
                packageInfo: t(({ row: n }) => [
                  c("div", {
                    class: "truncate",
                    title: n.packageFileName || "-"
                  }, o(n.packageFileName || "-"), 9, ot),
                  c("div", nt, o(ae(n.packageSizeBytes)), 1)
                ]),
                status: t(({ row: n }) => {
                  var _a, _b;
                  return [
                    s(g, {
                      type: (_b = (_a = I[n.status]) == null ? void 0 : _a.type) != null ? _b : "info",
                      effect: b(M)(n.status) ? "light" : "dark",
                      size: "small"
                    }, {
                      default: t(() => {
                        var _a2, _b2;
                        return [
                          b(M)(n.status) ? x("", true) : (r(), f("span", rt)),
                          u(" " + o((_b2 = (_a2 = I[n.status]) == null ? void 0 : _a2.label) != null ? _b2 : n.status), 1)
                        ];
                      }),
                      _: 2
                    }, 1032, [
                      "type",
                      "effect"
                    ])
                  ];
                }),
                skippedCount: t(({ row: n }) => [
                  n.skippedFileCount > 0 ? (r(), k(g, {
                    key: 0,
                    size: "small",
                    type: "warning",
                    effect: "plain"
                  }, {
                    default: t(() => [
                      u(o(n.skippedFileCount) + " \u9879 ", 1)
                    ]),
                    _: 2
                  }, 1024)) : (r(), f("span", ut, "0"))
                ]),
                autoRolledBack: t(({ row: n }) => [
                  n.autoRolledBack ? (r(), k(g, {
                    key: 0,
                    size: "small",
                    type: "warning"
                  }, {
                    default: t(() => [
                      u(" \u662F ")
                    ]),
                    _: 1
                  })) : (r(), f("span", dt, "\u5426"))
                ]),
                durationMs: t(({ row: n }) => [
                  c("span", ct, o(j(n.durationMs)), 1)
                ]),
                operation: t(({ row: n }) => [
                  c("div", pt, [
                    s(C, {
                      link: "",
                      type: b(M)(n.status) ? "primary" : "success",
                      size: "small",
                      onClick: (Ue) => xe(n)
                    }, {
                      default: t(() => [
                        u(o(b(M)(n.status) ? "\u67E5\u770B\u660E\u7EC6" : "\u67E5\u770B\u5B9E\u65F6\u8FDB\u5EA6"), 1)
                      ]),
                      _: 2
                    }, 1032, [
                      "type",
                      "onClick"
                    ]),
                    s(C, {
                      link: "",
                      type: "warning",
                      size: "small",
                      onClick: (Ue) => ne(n.serviceId)
                    }, {
                      default: t(() => [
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
          s(De, {
            modelValue: P.value,
            "onUpdate:modelValue": a[6] || (a[6] = (l) => P.value = l),
            title: "\u5347\u7EA7 / \u56DE\u6EDA\u6267\u884C\u660E\u7EC6",
            size: "760px",
            "destroy-on-close": ""
          }, {
            default: t(() => [
              Qe((r(), f("div", vt, [
                i.value ? (r(), f(T, {
                  key: 0
                }, [
                  _.value ? (r(), f("div", ft, [
                    c("div", mt, [
                      c("div", _t, [
                        c("span", gt, [
                          u(" \u6267\u884C\u9636\u6BB5\u8FDB\u5EA6 "),
                          H.value ? (r(), f("span", yt, " \uFF08\u6BCF 1 \u79D2\u81EA\u52A8\u5237\u65B0\uFF0C\u62B5\u8FBE\u7EC8\u6001\u81EA\u52A8\u505C\u6B62\uFF09 ")) : x("", true)
                        ]),
                        te.value ? (r(), k(g, {
                          key: 0,
                          size: "small",
                          type: "info",
                          effect: "plain"
                        }, {
                          default: t(() => [
                            u(o(te.value), 1)
                          ]),
                          _: 1
                        })) : x("", true)
                      ]),
                      _.value.status === "HealthChecking" && _.value.healthCheckRemainingSeconds != null ? (r(), k(g, {
                        key: 0,
                        type: "warning",
                        effect: "dark",
                        size: "small"
                      }, {
                        default: t(() => [
                          u(" \u5065\u5EB7\u89C2\u5BDF\u5012\u8BA1\u65F6\uFF1A" + o(_.value.healthCheckRemainingSeconds) + "s / " + o(_.value.healthCheckSeconds) + "s ", 1)
                        ]),
                        _: 1
                      })) : x("", true)
                    ]),
                    s(Ne, {
                      active: fe.value,
                      "process-status": me.value,
                      "finish-status": "success",
                      "align-center": "",
                      simple: ""
                    }, {
                      default: t(() => [
                        (r(true), f(T, null, A(ee.value, (l) => (r(), k(Pe, {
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
                  ])) : x("", true),
                  s(Ve, {
                    column: 2,
                    border: "",
                    size: "small"
                  }, {
                    default: t(() => [
                      s(y, {
                        label: "\u670D\u52A1\u540D"
                      }, {
                        default: t(() => [
                          c("span", kt, o(i.value.serviceName), 1)
                        ]),
                        _: 1
                      }),
                      s(y, {
                        label: "\u64CD\u4F5C\u7C7B\u578B"
                      }, {
                        default: t(() => [
                          s(g, {
                            type: i.value.operationType === "Rollback" ? "warning" : "primary",
                            size: "small"
                          }, {
                            default: t(() => [
                              u(o(i.value.operationType === "Rollback" ? "\u5907\u4EFD\u56DE\u6EDA" : "\u5B89\u5168\u5347\u7EA7"), 1)
                            ]),
                            _: 1
                          }, 8, [
                            "type"
                          ])
                        ]),
                        _: 1
                      }),
                      s(y, {
                        label: "\u6267\u884C\u72B6\u6001"
                      }, {
                        default: t(() => {
                          var _a, _b;
                          return [
                            s(g, {
                              type: (_b = (_a = I[i.value.status]) == null ? void 0 : _a.type) != null ? _b : "info",
                              size: "small"
                            }, {
                              default: t(() => {
                                var _a2, _b2;
                                return [
                                  u(o((_b2 = (_a2 = I[i.value.status]) == null ? void 0 : _a2.label) != null ? _b2 : i.value.status), 1)
                                ];
                              }),
                              _: 1
                            }, 8, [
                              "type"
                            ]),
                            i.value.autoRolledBack ? (r(), k(g, {
                              key: 0,
                              size: "small",
                              type: "warning",
                              class: "ml-1.5"
                            }, {
                              default: t(() => [
                                u(" \u81EA\u52A8\u56DE\u6EDA\u5DF2\u6062\u590D ")
                              ]),
                              _: 1
                            })) : x("", true)
                          ];
                        }),
                        _: 1
                      }),
                      s(y, {
                        label: "\u76EE\u6807\u7248\u672C"
                      }, {
                        default: t(() => [
                          u(o(i.value.targetVersion || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(y, {
                        label: "\u5347\u7EA7\u5305\u540D\u79F0"
                      }, {
                        default: t(() => [
                          u(o(i.value.packageFileName || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(y, {
                        label: "\u5347\u7EA7\u5305\u5927\u5C0F"
                      }, {
                        default: t(() => [
                          u(o(ae(i.value.packageSizeBytes)), 1)
                        ]),
                        _: 1
                      }),
                      s(y, {
                        label: "\u5F00\u59CB\u65F6\u95F4"
                      }, {
                        default: t(() => [
                          u(o(i.value.startedAt), 1)
                        ]),
                        _: 1
                      }),
                      s(y, {
                        label: "\u7ED3\u675F\u65F6\u95F4 / \u8017\u65F6"
                      }, {
                        default: t(() => [
                          u(o(i.value.finishedAt || "-") + "\uFF08" + o(j(i.value.durationMs)) + "\uFF09 ", 1)
                        ]),
                        _: 1
                      }),
                      s(y, {
                        label: "\u64CD\u4F5C\u4EBA"
                      }, {
                        default: t(() => [
                          u(o(i.value.operatorName || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(y, {
                        label: "\u8DF3\u8FC7\u4FDD\u7559\u6587\u4EF6\u6570"
                      }, {
                        default: t(() => [
                          u(o(i.value.skippedFiles.length) + " \u9879 ", 1)
                        ]),
                        _: 1
                      }),
                      s(y, {
                        label: "SHA256",
                        span: 2
                      }, {
                        default: t(() => [
                          c("code", bt, o(i.value.packageSha256 || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(y, {
                        label: "\u5907\u4EFD\u76EE\u5F55\u8DEF\u5F84",
                        span: 2
                      }, {
                        default: t(() => [
                          c("code", ht, o(i.value.backupPath || "-"), 1)
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  i.value.errorMessage ? (r(), k(Fe, {
                    key: 1,
                    type: i.value.autoRolledBack ? "warning" : "error",
                    "show-icon": "",
                    closable: false,
                    title: "\u9519\u8BEF / \u56DE\u6EDA\u539F\u56E0",
                    description: i.value.errorMessage
                  }, null, 8, [
                    "type",
                    "description"
                  ])) : x("", true),
                  c("div", null, [
                    xt,
                    i.value.steps.length > 0 ? (r(), k(Me, {
                      key: 0
                    }, {
                      default: t(() => [
                        (r(true), f(T, null, A(i.value.steps, (l, $) => (r(), k(Te, {
                          key: $,
                          type: l.isCompleted === false ? "primary" : l.isSuccess ? "success" : "danger",
                          timestamp: `${l.startedAt}${l.finishedAt ? ` ~ ${l.finishedAt}` : " (\u6267\u884C\u4E2D)"} \xB7 ${j(l.durationMs)}`
                        }, {
                          default: t(() => [
                            c("div", wt, [
                              c("span", null, o(l.stepName), 1),
                              s(g, {
                                size: "small",
                                effect: "plain",
                                class: "ml-1.5"
                              }, {
                                default: t(() => [
                                  u(o(l.stage), 1)
                                ]),
                                _: 2
                              }, 1024)
                            ]),
                            c("div", Ct, o(l.message), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type",
                          "timestamp"
                        ]))), 128))
                      ]),
                      _: 1
                    })) : (r(), f("div", St, "\u6682\u65E0\u6B65\u9AA4\u8BB0\u5F55"))
                  ]),
                  c("div", null, [
                    c("div", Rt, " \u4FDD\u7559\u767D\u540D\u5355\u8DF3\u8FC7\u4E0E .new \u5BF9\u6BD4\u6E05\u5355\uFF08\u5171 " + o(i.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    i.value.skippedFiles.length > 0 ? (r(), k(ze, {
                      key: 0,
                      data: i.value.skippedFiles,
                      border: "",
                      size: "small"
                    }, {
                      default: t(() => [
                        s(q, {
                          label: "\u73B0\u7F51\u4FDD\u7559\u6587\u4EF6",
                          prop: "relativePath",
                          "min-width": "200"
                        }, {
                          default: t(({ row: l }) => [
                            c("code", Pt, o(l.relativePath), 1)
                          ]),
                          _: 1
                        }),
                        s(q, {
                          label: "\u5904\u7406\u52A8\u4F5C",
                          width: "165"
                        }, {
                          default: t(({ row: l }) => [
                            s(g, {
                              type: le(l.action).type,
                              size: "small"
                            }, {
                              default: t(() => [
                                u(o(le(l.action).label), 1)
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
                          default: t(({ row: l }) => [
                            l.newFileRelativePath ? (r(), f("div", Nt, [
                              c("code", Vt, o(l.newFileRelativePath), 1),
                              s(C, {
                                link: "",
                                type: "primary",
                                size: "small",
                                onClick: ($) => re({
                                  serviceId: i.value.serviceId,
                                  relativePath: l.relativePath
                                })
                              }, {
                                default: t(() => [
                                  u(" \u5BF9\u6BD4 .new ")
                                ]),
                                _: 2
                              }, 1032, [
                                "onClick"
                              ])
                            ])) : (r(), f("span", Ft, "-"))
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "data"
                    ])) : (r(), f("div", Tt, " \u672C\u6B21\u6267\u884C\u672A\u89E6\u53D1\u4FDD\u7559\u6587\u4EF6\u8DF3\u8FC7\u6216 .new \u53E6\u5B58\u3002 "))
                  ])
                ], 64)) : x("", true)
              ])), [
                [
                  Be,
                  O.value
                ]
              ])
            ]),
            _: 1
          }, 8, [
            "modelValue"
          ]),
          s(et, {
            visible: U.value,
            "onUpdate:visible": a[7] || (a[7] = (l) => U.value = l),
            service: G.value,
            onCompleted: W,
            onOpenConfigDiff: re
          }, null, 8, [
            "visible",
            "service"
          ]),
          s(tt, {
            visible: K.value,
            "onUpdate:visible": a[8] || (a[8] = (l) => K.value = l),
            service: X.value,
            onCompleted: W
          }, null, 8, [
            "visible",
            "service"
          ]),
          s(at, {
            visible: Q.value,
            "onUpdate:visible": a[9] || (a[9] = (l) => Q.value = l),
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
  Wt as default
};
