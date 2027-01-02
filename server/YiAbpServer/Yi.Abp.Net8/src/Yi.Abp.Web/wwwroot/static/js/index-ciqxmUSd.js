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
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as Me, q as v, v as ie, y as ne, J as De, A as Ue, L as $e, aO as Ie, r as m, j as Ae, o as r, c as f, b as s, i as t, Q as N, R as I, h as b, aQ as Le, e as k, g as u, f as c, U as n, V as w, w as Oe, a4 as He, aA as oe, __tla as __tla_0 } from "./index-CDYRLFwy.js";
import { R as Ke, P as Qe, __tla as __tla_1 } from "./refresh-BiF9AbNq.js";
import { u as A, __tla as __tla_2 } from "./hooks-NAIvZLkS.js";
import { a as je, __tla as __tla_3 } from "./service-X13EO_ZV.js";
import { i as T, g as qe, a as re, b as ue, __tla as __tla_4 } from "./upgrade-2cQjhmB7.js";
import { _ as We, __tla as __tla_5 } from "./UpgradeDrawer.vue_vue_type_script_setup_true_lang-Bjq7uLlU.js";
import { _ as Ee, __tla as __tla_6 } from "./BackupRollbackDrawer.vue_vue_type_script_setup_true_lang-B2V_EAYA.js";
import { _ as Je, __tla as __tla_7 } from "./ConfigDrawer.vue_vue_type_script_setup_true_lang-CfnpbZil.js";
import "./sortable.esm-DI2ApVGn.js";
import { __tla as __tla_8 } from "./epTheme-CODC9gzF.js";
import { __tla as __tla_9 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-D8pxWWky.js";
import { __tla as __tla_10 } from "./config-DrMPLLom.js";
import { __tla as __tla_11 } from "./ConfigDiffDialog-C9ebe_vc.js";
let It;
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
  let Ge, Xe, Ye, Ze, et, tt, at, lt, st, it, nt, ot, rt, ut, dt, ct, pt, mt, ft, vt, _t, gt, yt, bt, kt, ht, xt, wt;
  Ge = {
    class: "main"
  };
  Xe = {
    class: "font-mono font-medium"
  };
  Ye = {
    key: 1,
    class: "text-gray-400"
  };
  Ze = [
    "title"
  ];
  et = {
    class: "text-[11px] text-gray-400"
  };
  tt = {
    key: 0,
    class: "inline-block w-1.5 h-1.5 rounded-full bg-white animate-pulse mr-1 align-middle"
  };
  at = {
    key: 1,
    class: "text-gray-400"
  };
  lt = {
    key: 1,
    class: "text-gray-400"
  };
  st = {
    class: "text-xs"
  };
  it = {
    class: "flex items-center gap-2"
  };
  nt = {
    class: "flex flex-col gap-4 min-h-[240px]"
  };
  ot = {
    key: 0,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-2.5"
  };
  rt = {
    class: "flex flex-wrap items-center justify-between gap-2 text-xs"
  };
  ut = {
    class: "font-medium"
  };
  dt = {
    key: 0,
    class: "text-blue-500 font-normal ml-1"
  };
  ct = {
    class: "font-mono font-medium"
  };
  pt = {
    class: "font-mono text-xs break-all"
  };
  mt = {
    class: "font-mono text-xs break-all"
  };
  ft = c("div", {
    class: "text-sm font-medium mb-2"
  }, "\u6267\u884C\u6B65\u9AA4\u65F6\u95F4\u8F74", -1);
  vt = {
    class: "text-xs font-medium"
  };
  _t = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  gt = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  yt = {
    class: "text-sm font-medium mb-2"
  };
  bt = {
    class: "font-mono text-xs"
  };
  kt = {
    key: 0,
    class: "flex items-center justify-between gap-2"
  };
  ht = {
    class: "font-mono text-xs text-blue-600 truncate"
  };
  xt = {
    key: 1,
    class: "text-gray-400"
  };
  wt = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  It = Me({
    name: "KeeperUpgrades",
    __name: "index",
    setup(Ct) {
      const W = v(), B = v(false), C = v([]), E = v([]), R = v(false), L = v(false), i = v(null), _ = v(null), O = v(false);
      let z = null, M = false;
      const D = v(false), J = v(null), H = v(false), G = v(null), K = v(false), X = v(null), de = [
        "\u51C6\u5907\u6821\u9A8C",
        "\u505C\u6B62\u670D\u52A1",
        "\u65E5\u671F\u5907\u4EFD",
        "\u76EE\u5F55\u90E8\u7F72",
        "\u542F\u52A8\u670D\u52A1",
        "\u5065\u5EB7\u89C2\u5BDF"
      ], ce = ie(() => _.value ? _.value.status === "Succeeded" ? 6 : Math.max(0, Math.min(5, _.value.currentStageIndex)) : 0), pe = ie(() => {
        var _a;
        const e = (_a = _.value) == null ? void 0 : _a.status;
        return e ? e === "Succeeded" ? "finish" : e === "Failed" || e === "RolledBack" ? "error" : "process" : "process";
      }), p = ne({
        serviceId: "",
        operationType: "",
        status: "",
        keyword: "",
        skipCount: 1,
        maxResultCount: 15
      }), P = ne({
        total: 0,
        pageSize: 15,
        currentPage: 1,
        background: true
      }), U = {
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
      }, me = [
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
      ], fe = [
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
      function Y(e) {
        return !e || e <= 0 ? "-" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function Q(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function Z(e) {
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
      function ee() {
        return __async(this, null, function* () {
          try {
            const e = yield je({
              skipCount: 1,
              maxResultCount: 200
            });
            C.value = e.data.items || [];
          } catch (e) {
          }
        });
      }
      function h() {
        return __async(this, null, function* () {
          B.value = true;
          try {
            const e = __spreadValues({}, He(p));
            e.serviceId || delete e.serviceId, e.operationType || delete e.operationType, e.status || delete e.status, e.keyword || delete e.keyword;
            const a = yield qe(e);
            E.value = a.data.items || [], P.total = a.data.totalCount || 0;
          } catch (e) {
          } finally {
            B.value = false;
          }
        });
      }
      function ve() {
        var _a;
        (_a = W.value) == null ? void 0 : _a.resetFields(), p.serviceId = "", p.operationType = "", p.status = "", p.keyword = "", p.skipCount = 1, P.currentPage = 1, h();
      }
      function _e(e) {
        p.maxResultCount = e, P.pageSize = e, h();
      }
      function ge(e) {
        p.skipCount = e, P.currentPage = e, h();
      }
      function S() {
        z !== null && (clearInterval(z), z = null), O.value = false, M = false;
      }
      function te(e) {
        return __async(this, null, function* () {
          var _a;
          if (!(M || !e)) {
            M = true;
            try {
              const d = (yield ue(e)).data;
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
                  const V = yield re(e);
                  i.value = V.data;
                } catch (e2) {
                }
                h();
              }
            } catch (e2) {
            } finally {
              M = false;
            }
          }
        });
      }
      function ye(e) {
        S(), O.value = true, te(e), z = setInterval(() => {
          te(e);
        }, 1e3);
      }
      function be(e) {
        return __async(this, null, function* () {
          S(), R.value = true, L.value = true, i.value = null, _.value = null;
          try {
            const a = yield re(e.id);
            if (i.value = a.data, !T(a.data.status)) ye(e.id);
            else try {
              const d = yield ue(e.id);
              _.value = d.data;
            } catch (e2) {
            }
          } catch (e2) {
          } finally {
            L.value = false;
          }
        });
      }
      function ae(e) {
        var _a;
        const a = e || p.serviceId;
        return a ? (_a = C.value.find((d) => d.id === a)) != null ? _a : null : C.value.length === 1 ? C.value[0] : null;
      }
      function ke(e) {
        const a = ae(e);
        if (!a) {
          oe("\u8BF7\u5148\u5728\u7B5B\u9009\u680F\u4E2D\u9009\u62E9\u4E00\u4E2A\u6258\u7BA1\u670D\u52A1", {
            type: "warning"
          });
          return;
        }
        J.value = {
          id: a.id,
          serviceName: a.serviceName,
          deployMode: a.deployMode,
          displayName: a.displayName,
          currentVersion: a.currentVersion,
          preservePatterns: a.preservePatterns,
          autoRollbackOnFail: a.autoRollbackOnFail,
          stopTimeoutSeconds: a.stopTimeoutSeconds,
          healthCheckSeconds: a.healthCheckSeconds
        }, D.value = true;
      }
      function le(e) {
        const a = ae(e);
        if (!a) {
          oe("\u8BF7\u5148\u5728\u7B5B\u9009\u680F\u4E2D\u9009\u62E9\u4E00\u4E2A\u6258\u7BA1\u670D\u52A1", {
            type: "warning"
          });
          return;
        }
        G.value = {
          id: a.id,
          serviceName: a.serviceName,
          deployMode: a.deployMode,
          displayName: a.displayName,
          currentVersion: a.currentVersion
        }, H.value = true;
      }
      function se(e) {
        var _a;
        const a = C.value.find((d) => d.id === e.serviceId);
        D.value = false, R.value = false, X.value = {
          id: e.serviceId,
          serviceName: (a == null ? void 0 : a.serviceName) || ((_a = i.value) == null ? void 0 : _a.serviceName) || "",
          deployMode: a == null ? void 0 : a.deployMode,
          displayName: a == null ? void 0 : a.displayName,
          initialFilePath: e.relativePath,
          autoDiffNew: true
        }, K.value = true;
      }
      function j() {
        ee(), h();
      }
      return De(R, (e) => {
        e || S();
      }), Ue(() => {
        ee(), h();
      }), $e(() => {
        S();
      }), Ie(() => {
        S();
      }), (e, a) => {
        const d = m("el-option"), V = m("el-select"), F = m("el-form-item"), he = m("el-input"), x = m("el-button"), xe = m("el-form"), y = m("el-tag"), we = m("pure-table"), Ce = m("el-step"), Se = m("el-steps"), g = m("el-descriptions-item"), Re = m("el-descriptions"), Pe = m("el-alert"), Ve = m("el-timeline-item"), Fe = m("el-timeline"), q = m("el-table-column"), Ne = m("el-table"), Te = m("el-drawer"), Be = Ae("loading");
        return r(), f("div", Ge, [
          s(xe, {
            ref_key: "searchFormRef",
            ref: W,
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
                      (r(true), f(N, null, I(C.value, (l) => (r(), b(d, {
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
                      (r(), f(N, null, I(me, (l) => s(d, {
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
                  s(he, {
                    modelValue: p.keyword,
                    "onUpdate:modelValue": a[3] || (a[3] = (l) => p.keyword = l),
                    placeholder: "\u670D\u52A1\u540D / \u5305\u540D / \u7248\u672C / \u64CD\u4F5C\u4EBA",
                    clearable: "",
                    class: "!w-[220px]",
                    onKeyup: Le(h, [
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
                  s(x, {
                    type: "primary",
                    icon: k(A)("ri:search-line"),
                    loading: B.value,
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
                  s(x, {
                    icon: k(A)(k(Ke)),
                    onClick: ve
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
          s(k(Qe), {
            title: "\u5347\u7EA7\u4E0E\u56DE\u6EDA\u4E2D\u5FC3",
            columns: fe,
            onRefresh: h
          }, {
            buttons: t(() => [
              s(x, {
                type: "primary",
                icon: k(A)("ri:upload-cloud-2-line"),
                onClick: a[4] || (a[4] = (l) => ke())
              }, {
                default: t(() => [
                  u(" \u53D1\u8D77\u5B89\u5168\u5347\u7EA7 ")
                ]),
                _: 1
              }, 8, [
                "icon"
              ]),
              s(x, {
                type: "warning",
                icon: k(A)("ri:history-line"),
                onClick: a[5] || (a[5] = (l) => le())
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
              s(we, {
                "row-key": "id",
                adaptive: "",
                adaptiveConfig: {
                  offsetBottom: 108
                },
                "align-whole": "left",
                "table-layout": "auto",
                loading: B.value,
                size: l,
                data: E.value,
                columns: $,
                pagination: P,
                paginationSmall: l === "small",
                "header-cell-style": {
                  background: "var(--el-fill-color-light)",
                  color: "var(--el-text-color-primary)"
                },
                onPageSizeChange: _e,
                onPageCurrentChange: ge
              }, {
                serviceName: t(({ row: o }) => [
                  c("span", Xe, n(o.serviceName), 1)
                ]),
                operationType: t(({ row: o }) => [
                  s(y, {
                    type: o.operationType === "Rollback" ? "warning" : "primary",
                    size: "small",
                    effect: "light"
                  }, {
                    default: t(() => [
                      u(n(o.operationType === "Rollback" ? "\u5907\u4EFD\u56DE\u6EDA" : "\u5B89\u5168\u5347\u7EA7"), 1)
                    ]),
                    _: 2
                  }, 1032, [
                    "type"
                  ])
                ]),
                targetVersion: t(({ row: o }) => [
                  o.targetVersion ? (r(), b(y, {
                    key: 0,
                    size: "small",
                    effect: "plain"
                  }, {
                    default: t(() => [
                      u(n(o.targetVersion), 1)
                    ]),
                    _: 2
                  }, 1024)) : (r(), f("span", Ye, "-"))
                ]),
                packageInfo: t(({ row: o }) => [
                  c("div", {
                    class: "truncate",
                    title: o.packageFileName || "-"
                  }, n(o.packageFileName || "-"), 9, Ze),
                  c("div", et, n(Y(o.packageSizeBytes)), 1)
                ]),
                status: t(({ row: o }) => {
                  var _a, _b;
                  return [
                    s(y, {
                      type: (_b = (_a = U[o.status]) == null ? void 0 : _a.type) != null ? _b : "info",
                      effect: k(T)(o.status) ? "light" : "dark",
                      size: "small"
                    }, {
                      default: t(() => {
                        var _a2, _b2;
                        return [
                          k(T)(o.status) ? w("", true) : (r(), f("span", tt)),
                          u(" " + n((_b2 = (_a2 = U[o.status]) == null ? void 0 : _a2.label) != null ? _b2 : o.status), 1)
                        ];
                      }),
                      _: 2
                    }, 1032, [
                      "type",
                      "effect"
                    ])
                  ];
                }),
                skippedCount: t(({ row: o }) => [
                  o.skippedFileCount > 0 ? (r(), b(y, {
                    key: 0,
                    size: "small",
                    type: "warning",
                    effect: "plain"
                  }, {
                    default: t(() => [
                      u(n(o.skippedFileCount) + " \u9879 ", 1)
                    ]),
                    _: 2
                  }, 1024)) : (r(), f("span", at, "0"))
                ]),
                autoRolledBack: t(({ row: o }) => [
                  o.autoRolledBack ? (r(), b(y, {
                    key: 0,
                    size: "small",
                    type: "warning"
                  }, {
                    default: t(() => [
                      u(" \u662F ")
                    ]),
                    _: 1
                  })) : (r(), f("span", lt, "\u5426"))
                ]),
                durationMs: t(({ row: o }) => [
                  c("span", st, n(Q(o.durationMs)), 1)
                ]),
                operation: t(({ row: o }) => [
                  c("div", it, [
                    s(x, {
                      link: "",
                      type: k(T)(o.status) ? "primary" : "success",
                      size: "small",
                      onClick: (ze) => be(o)
                    }, {
                      default: t(() => [
                        u(n(k(T)(o.status) ? "\u67E5\u770B\u660E\u7EC6" : "\u67E5\u770B\u5B9E\u65F6\u8FDB\u5EA6"), 1)
                      ]),
                      _: 2
                    }, 1032, [
                      "type",
                      "onClick"
                    ]),
                    s(x, {
                      link: "",
                      type: "warning",
                      size: "small",
                      onClick: (ze) => le(o.serviceId)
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
          s(Te, {
            modelValue: R.value,
            "onUpdate:modelValue": a[6] || (a[6] = (l) => R.value = l),
            title: "\u5347\u7EA7 / \u56DE\u6EDA\u6267\u884C\u660E\u7EC6",
            size: "760px",
            "destroy-on-close": ""
          }, {
            default: t(() => [
              Oe((r(), f("div", nt, [
                i.value ? (r(), f(N, {
                  key: 0
                }, [
                  _.value ? (r(), f("div", ot, [
                    c("div", rt, [
                      c("span", ut, [
                        u(" \u6267\u884C\u9636\u6BB5\u8FDB\u5EA6 "),
                        O.value ? (r(), f("span", dt, " \uFF08\u6BCF 1 \u79D2\u81EA\u52A8\u5237\u65B0\uFF0C\u62B5\u8FBE\u7EC8\u6001\u81EA\u52A8\u505C\u6B62\uFF09 ")) : w("", true)
                      ]),
                      _.value.status === "HealthChecking" && _.value.healthCheckRemainingSeconds != null ? (r(), b(y, {
                        key: 0,
                        type: "warning",
                        effect: "dark",
                        size: "small"
                      }, {
                        default: t(() => [
                          u(" \u5065\u5EB7\u89C2\u5BDF\u5012\u8BA1\u65F6\uFF1A" + n(_.value.healthCheckRemainingSeconds) + "s / " + n(_.value.healthCheckSeconds) + "s ", 1)
                        ]),
                        _: 1
                      })) : w("", true)
                    ]),
                    s(Se, {
                      active: ce.value,
                      "process-status": pe.value,
                      "finish-status": "success",
                      "align-center": "",
                      simple: ""
                    }, {
                      default: t(() => [
                        (r(), f(N, null, I(de, (l) => s(Ce, {
                          key: l,
                          title: l
                        }, null, 8, [
                          "title"
                        ])), 64))
                      ]),
                      _: 1
                    }, 8, [
                      "active",
                      "process-status"
                    ])
                  ])) : w("", true),
                  s(Re, {
                    column: 2,
                    border: "",
                    size: "small"
                  }, {
                    default: t(() => [
                      s(g, {
                        label: "\u670D\u52A1\u540D"
                      }, {
                        default: t(() => [
                          c("span", ct, n(i.value.serviceName), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u64CD\u4F5C\u7C7B\u578B"
                      }, {
                        default: t(() => [
                          s(y, {
                            type: i.value.operationType === "Rollback" ? "warning" : "primary",
                            size: "small"
                          }, {
                            default: t(() => [
                              u(n(i.value.operationType === "Rollback" ? "\u5907\u4EFD\u56DE\u6EDA" : "\u5B89\u5168\u5347\u7EA7"), 1)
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
                        default: t(() => {
                          var _a, _b;
                          return [
                            s(y, {
                              type: (_b = (_a = U[i.value.status]) == null ? void 0 : _a.type) != null ? _b : "info",
                              size: "small"
                            }, {
                              default: t(() => {
                                var _a2, _b2;
                                return [
                                  u(n((_b2 = (_a2 = U[i.value.status]) == null ? void 0 : _a2.label) != null ? _b2 : i.value.status), 1)
                                ];
                              }),
                              _: 1
                            }, 8, [
                              "type"
                            ]),
                            i.value.autoRolledBack ? (r(), b(y, {
                              key: 0,
                              size: "small",
                              type: "warning",
                              class: "ml-1.5"
                            }, {
                              default: t(() => [
                                u(" \u81EA\u52A8\u56DE\u6EDA\u5DF2\u6062\u590D ")
                              ]),
                              _: 1
                            })) : w("", true)
                          ];
                        }),
                        _: 1
                      }),
                      s(g, {
                        label: "\u76EE\u6807\u7248\u672C"
                      }, {
                        default: t(() => [
                          u(n(i.value.targetVersion || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u5347\u7EA7\u5305\u540D\u79F0"
                      }, {
                        default: t(() => [
                          u(n(i.value.packageFileName || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u5347\u7EA7\u5305\u5927\u5C0F"
                      }, {
                        default: t(() => [
                          u(n(Y(i.value.packageSizeBytes)), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u5F00\u59CB\u65F6\u95F4"
                      }, {
                        default: t(() => [
                          u(n(i.value.startedAt), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u7ED3\u675F\u65F6\u95F4 / \u8017\u65F6"
                      }, {
                        default: t(() => [
                          u(n(i.value.finishedAt || "-") + "\uFF08" + n(Q(i.value.durationMs)) + "\uFF09 ", 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u64CD\u4F5C\u4EBA"
                      }, {
                        default: t(() => [
                          u(n(i.value.operatorName || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u8DF3\u8FC7\u4FDD\u7559\u6587\u4EF6\u6570"
                      }, {
                        default: t(() => [
                          u(n(i.value.skippedFiles.length) + " \u9879 ", 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "SHA256",
                        span: 2
                      }, {
                        default: t(() => [
                          c("code", pt, n(i.value.packageSha256 || "-"), 1)
                        ]),
                        _: 1
                      }),
                      s(g, {
                        label: "\u5907\u4EFD\u76EE\u5F55\u8DEF\u5F84",
                        span: 2
                      }, {
                        default: t(() => [
                          c("code", mt, n(i.value.backupPath || "-"), 1)
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  i.value.errorMessage ? (r(), b(Pe, {
                    key: 1,
                    type: i.value.autoRolledBack ? "warning" : "error",
                    "show-icon": "",
                    closable: false,
                    title: "\u9519\u8BEF / \u56DE\u6EDA\u539F\u56E0",
                    description: i.value.errorMessage
                  }, null, 8, [
                    "type",
                    "description"
                  ])) : w("", true),
                  c("div", null, [
                    ft,
                    i.value.steps.length > 0 ? (r(), b(Fe, {
                      key: 0
                    }, {
                      default: t(() => [
                        (r(true), f(N, null, I(i.value.steps, (l, $) => (r(), b(Ve, {
                          key: $,
                          type: l.isCompleted === false ? "primary" : l.isSuccess ? "success" : "danger",
                          timestamp: `${l.startedAt}${l.finishedAt ? ` ~ ${l.finishedAt}` : " (\u6267\u884C\u4E2D)"} \xB7 ${Q(l.durationMs)}`
                        }, {
                          default: t(() => [
                            c("div", vt, [
                              c("span", null, n(l.stepName), 1),
                              s(y, {
                                size: "small",
                                effect: "plain",
                                class: "ml-1.5"
                              }, {
                                default: t(() => [
                                  u(n(l.stage), 1)
                                ]),
                                _: 2
                              }, 1024)
                            ]),
                            c("div", _t, n(l.message), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type",
                          "timestamp"
                        ]))), 128))
                      ]),
                      _: 1
                    })) : (r(), f("div", gt, "\u6682\u65E0\u6B65\u9AA4\u8BB0\u5F55"))
                  ]),
                  c("div", null, [
                    c("div", yt, " \u4FDD\u7559\u767D\u540D\u5355\u8DF3\u8FC7\u4E0E .new \u5BF9\u6BD4\u6E05\u5355\uFF08\u5171 " + n(i.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    i.value.skippedFiles.length > 0 ? (r(), b(Ne, {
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
                            c("code", bt, n(l.relativePath), 1)
                          ]),
                          _: 1
                        }),
                        s(q, {
                          label: "\u5904\u7406\u52A8\u4F5C",
                          width: "165"
                        }, {
                          default: t(({ row: l }) => [
                            s(y, {
                              type: Z(l.action).type,
                              size: "small"
                            }, {
                              default: t(() => [
                                u(n(Z(l.action).label), 1)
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
                            l.newFileRelativePath ? (r(), f("div", kt, [
                              c("code", ht, n(l.newFileRelativePath), 1),
                              s(x, {
                                link: "",
                                type: "primary",
                                size: "small",
                                onClick: ($) => se({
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
                            ])) : (r(), f("span", xt, "-"))
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "data"
                    ])) : (r(), f("div", wt, " \u672C\u6B21\u6267\u884C\u672A\u89E6\u53D1\u4FDD\u7559\u6587\u4EF6\u8DF3\u8FC7\u6216 .new \u53E6\u5B58\u3002 "))
                  ])
                ], 64)) : w("", true)
              ])), [
                [
                  Be,
                  L.value
                ]
              ])
            ]),
            _: 1
          }, 8, [
            "modelValue"
          ]),
          s(We, {
            visible: D.value,
            "onUpdate:visible": a[7] || (a[7] = (l) => D.value = l),
            service: J.value,
            onCompleted: j,
            onOpenConfigDiff: se
          }, null, 8, [
            "visible",
            "service"
          ]),
          s(Ee, {
            visible: H.value,
            "onUpdate:visible": a[8] || (a[8] = (l) => H.value = l),
            service: G.value,
            onCompleted: j
          }, null, 8, [
            "visible",
            "service"
          ]),
          s(Je, {
            visible: K.value,
            "onUpdate:visible": a[9] || (a[9] = (l) => K.value = l),
            service: X.value,
            onRestarted: j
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
  It as default
};
