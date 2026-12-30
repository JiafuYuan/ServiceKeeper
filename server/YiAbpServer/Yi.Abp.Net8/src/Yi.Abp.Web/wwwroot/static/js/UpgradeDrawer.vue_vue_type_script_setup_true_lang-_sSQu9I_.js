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
import { d as ve, v as K, q as m, J as pe, r as d, o as r, h as g, i as s, c as _, b as o, f as t, U as n, g as i, V as f, Q as C, R as A, aA as z, aP as me, __tla as __tla_0 } from "./index-CgKz9MIP.js";
import { _ as _e, __tla as __tla_1 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-Bqq0Y-VW.js";
import { h as fe, __tla as __tla_2 } from "./service-BvDYF1k6.js";
import { u as ge, e as ye, __tla as __tla_3 } from "./upgrade-UQHEx3OM.js";
let it;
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
  let be, xe, he, ke, we, Ve, Pe, $e, ze, Se, Be, Fe, Te, Ce, Ne, Re, Ue, Me, Le, Ee, De, Ae, Oe, je, We, qe, He, Ze, Je, Ke, Qe, Ge, Ie, Xe, Ye, et, tt, lt, at;
  be = {
    key: 0,
    class: "flex flex-col gap-4"
  };
  xe = {
    class: "font-mono font-medium"
  };
  he = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3"
  };
  ke = {
    class: "flex items-center justify-between gap-2 mb-2"
  };
  we = t("div", {
    class: "text-xs font-medium text-gray-600 dark:text-gray-300"
  }, [
    i(" \u5F53\u524D\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355\uFF08\u4E0D\u8986\u76D6\u3001\u4E0D\u5220\u9664\u7EBF\u4E0A\u72EC\u6709\u6587\u4EF6\u5982 "),
    t("code", null, ".pfx"),
    i("\uFF0C\u65B0\u5305\u540C\u540D\u6587\u4EF6\u53E6\u5B58\u4E3A "),
    t("code", null, ".new"),
    i("\uFF09 ")
  ], -1);
  Ve = {
    class: "flex flex-wrap gap-1.5"
  };
  Pe = {
    key: 0,
    class: "text-xs text-gray-400"
  };
  $e = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  ze = t("div", {
    class: "text-sm font-medium"
  }, "1. \u4E0A\u4F20 .zip \u5347\u7EA7\u5305\u5E76\u6267\u884C\u5B89\u5168\u9884\u68C0", -1);
  Se = t("div", {
    class: "py-2"
  }, [
    t("div", {
      class: "text-sm text-gray-600 dark:text-gray-300"
    }, [
      i(" \u5C06 "),
      t("strong", null, ".zip"),
      i(" \u5347\u7EA7\u5305\u62D6\u62FD\u5230\u6B64\u5904\uFF0C\u6216 "),
      t("span", {
        class: "text-blue-500"
      }, "\u70B9\u51FB\u9009\u62E9\u6587\u4EF6")
    ]),
    t("div", {
      class: "text-xs text-gray-400 mt-1"
    }, " \u670D\u52A1\u7AEF\u5B9E\u65F6\u6267\u884C ZipSlip / ZipBomb / \u7B26\u53F7\u94FE\u63A5 / \u5927\u5C0F\u5199\u51B2\u7A81\u5B89\u5168\u9884\u68C0\u5E76\u8BA1\u7B97 SHA256 ")
  ], -1);
  Be = {
    key: 2,
    class: "bg-green-50 dark:bg-green-900/20 border border-green-200 dark:border-green-800 rounded p-3 text-xs flex flex-col gap-1.5"
  };
  Fe = {
    class: "flex items-center justify-between gap-2"
  };
  Te = {
    class: "font-medium text-green-700 dark:text-green-300"
  };
  Ce = {
    class: "text-gray-600 dark:text-gray-300 break-all"
  };
  Ne = {
    class: "font-mono"
  };
  Re = {
    class: "flex flex-wrap items-center gap-1 mt-0.5"
  };
  Ue = t("span", {
    class: "text-gray-500"
  }, "\u9876\u5C42\u6761\u76EE\u9884\u89C8\uFF1A", -1);
  Me = {
    key: 0,
    class: "text-gray-400"
  };
  Le = {
    key: 0,
    class: "text-amber-600 dark:text-amber-400 mt-0.5"
  };
  Ee = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  De = t("div", {
    class: "text-sm font-medium"
  }, "2. \u914D\u7F6E\u5347\u7EA7\u53C2\u6570", -1);
  Ae = {
    class: "text-xs text-gray-400 mt-1 w-full"
  };
  Oe = t("span", {
    class: "text-xs text-gray-400 ml-2"
  }, " \u4EC5\u5F53\u5305\u5185\u5168\u90E8\u5185\u5BB9\u4F4D\u4E8E\u552F\u4E00\u9876\u5C42\u6587\u4EF6\u5939\u4E0B\u65F6\u5265\u79BB\u8BE5\u5C42 ", -1);
  je = t("span", {
    class: "text-xs text-gray-400 ml-2"
  }, " \u542F\u52A8\u5931\u8D25\u6216\u5065\u5EB7\u89C2\u5BDF\u671F\u5D29\u6E83\u65F6\u81EA\u52A8\u4F7F\u7528\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u6062\u590D ", -1);
  We = {
    class: "flex justify-end"
  };
  qe = {
    key: 0,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  He = {
    class: "flex items-center justify-between gap-2"
  };
  Ze = t("div", {
    class: "text-sm font-medium"
  }, "3. \u5347\u7EA7\u6267\u884C\u7ED3\u679C", -1);
  Je = {
    class: "flex items-center gap-2"
  };
  Ke = {
    class: "text-xs text-gray-500"
  };
  Qe = {
    key: 1,
    class: "text-xs text-gray-500 break-all"
  };
  Ge = {
    class: "font-mono"
  };
  Ie = t("div", {
    class: "text-xs font-medium text-gray-500 mb-2"
  }, "\u9636\u6BB5\u6B65\u9AA4\u65F6\u95F4\u8F74", -1);
  Xe = {
    class: "text-xs font-medium"
  };
  Ye = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  et = {
    class: "text-xs font-medium text-gray-500 mb-2"
  };
  tt = {
    key: 0,
    class: "font-mono text-xs"
  };
  lt = {
    key: 1,
    class: "text-gray-400"
  };
  at = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  it = ve({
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
      "preserve-updated"
    ],
    setup(Q, { emit: G }) {
      const p = Q, N = G, O = K({
        get: () => p.visible,
        set: (e) => N("update:visible", e)
      }), R = m(false), U = m(false), S = m([]), V = m(false), h = m(0), k = m(""), c = m(null), P = m(""), B = m(false), F = m(true), $ = m(false), M = K(() => {
        var _a;
        return ((_a = p.service) == null ? void 0 : _a.deployMode) === "WebDirectory";
      }), y = m(false), w = m(""), u = m(null), j = {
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
      function I(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function W(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function L(e, a) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (e == null ? void 0 : e.message) || a;
      }
      function q(e) {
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
      function X() {
        var _a, _b, _c;
        V.value = false, h.value = 0, k.value = "", c.value = null, P.value = "", B.value = false, F.value = (_b = (_a = p.service) == null ? void 0 : _a.autoRollbackOnFail) != null ? _b : true, $.value = false, y.value = false, w.value = "", u.value = null, S.value = [
          ...((_c = p.service) == null ? void 0 : _c.preservePatterns) || []
        ];
      }
      function Y(e) {
        return __async(this, null, function* () {
          if (p.service) {
            U.value = true;
            try {
              const a = yield fe(p.service.id, e);
              S.value = a.data.preservePatterns || [], z("\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355\u5DF2\u66F4\u65B0\uFF0C\u672C\u6B21\u5347\u7EA7\u5C06\u7ACB\u5373\u751F\u6548", {
                type: "success"
              }), N("preserve-updated");
            } catch (a) {
              z(L(a, "\u66F4\u65B0\u4FDD\u7559\u767D\u540D\u5355\u5931\u8D25"), {
                type: "error"
              });
            } finally {
              U.value = false;
            }
          }
        });
      }
      function ee(e) {
        return __async(this, null, function* () {
          if (!p.service) return;
          const a = e.file;
          if (!a.name.toLowerCase().endsWith(".zip")) {
            k.value = "\u4EC5\u652F\u6301\u4E0A\u4F20 .zip \u683C\u5F0F\u7684\u5347\u7EA7\u5305\u6587\u4EF6\u3002";
            return;
          }
          V.value = true, h.value = 0, k.value = "", c.value = null, u.value = null, w.value = "";
          try {
            const v = yield ge(p.service.id, a, (x) => {
              h.value = x;
            });
            c.value = v.data, h.value = 100, B.value = v.data.suggestedStripTopLevel, z("\u5347\u7EA7\u5305\u4E0A\u4F20\u4E0E\u5B89\u5168\u9884\u68C0\u901A\u8FC7", {
              type: "success"
            });
          } catch (v) {
            k.value = L(v, "\u5347\u7EA7\u5305\u4E0A\u4F20\u6216\u5B89\u5168\u9884\u68C0\u5931\u8D25"), c.value = null;
          } finally {
            V.value = false;
          }
        });
      }
      function te() {
        return __async(this, null, function* () {
          if (!p.service || !c.value) return;
          const e = P.value.trim() ? `\u76EE\u6807\u7248\u672C\uFF1A${P.value.trim()}\uFF0C` : "", a = $.value ? "\u3010\u589E\u91CF\u8986\u76D6\uFF1A\u4E0D\u5220\u9664\u8001\u76EE\u5F55\u5176\u4ED6\u6587\u4EF6\u3011" : "\u3010\u955C\u50CF\u66FF\u6362\uFF1A\u53D7\u767D\u540D\u5355\u4FDD\u62A4\u3011", v = M.value ? `\u5C06\u4F9D\u6B21\u6267\u884C\u65E5\u671F\u5907\u4EFD\u4E0E\u76EE\u5F55\u6587\u4EF6\u66FF\u6362${a}\uFF08\u7EAF\u76EE\u5F55\u53D1\u5E03\uFF0C\u8DF3\u8FC7\u505C\u670D/\u542F\u670D\uFF09\u3002` : `\u5C06\u4F9D\u6B21\u6267\u884C\u505C\u670D\u3001\u65E5\u671F\u5907\u4EFD\u3001\u76EE\u5F55\u6587\u4EF6\u90E8\u7F72${a}\u3001\u542F\u52A8\u4E0E\u5065\u5EB7\u89C2\u5BDF\u3002`, x = F.value ? "\u5931\u8D25\u65F6\u5C06\u81EA\u52A8\u56DE\u6EDA\u81F3\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u3002" : "\u5DF2\u5173\u95ED\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA\uFF0C\u8BF7\u6CE8\u610F\u98CE\u9669\u3002";
          try {
            yield me.confirm(`\u786E\u5B9A\u5BF9\u300C${p.service.serviceName}\u300D\u6267\u884C\u5B89\u5168\u53D1\u5E03\u5417\uFF1F${e}${v}${x}`, "\u786E\u8BA4\u5F00\u59CB\u5B89\u5168\u53D1\u5E03", {
              confirmButtonText: "\u786E\u8BA4\u5F00\u59CB\u53D1\u5E03",
              cancelButtonText: "\u53D6\u6D88",
              type: "warning"
            });
          } catch (e2) {
            return;
          }
          y.value = true, w.value = "", u.value = null;
          try {
            const b = yield ye(p.service.id, {
              packageToken: c.value.packageToken,
              targetVersion: P.value.trim() || void 0,
              stripTopLevelDirectory: B.value,
              autoRollbackOnFail: F.value,
              incrementalOverlay: $.value
            });
            u.value = b.data, b.data.status === "Succeeded" ? z(`\u670D\u52A1\u300C${p.service.serviceName}\u300D\u5347\u7EA7\u6210\u529F`, {
              type: "success"
            }) : b.data.status === "RolledBack" ? z("\u5347\u7EA7\u5065\u5EB7\u68C0\u67E5\u672A\u901A\u8FC7\uFF0C\u5DF2\u81EA\u52A8\u56DE\u6EDA\u5E76\u6062\u590D\u65E7\u7248\u672C\u8FD0\u884C", {
              type: "warning"
            }) : z(b.data.errorMessage || "\u5347\u7EA7\u6267\u884C\u5931\u8D25\uFF0C\u8BF7\u67E5\u770B\u6B65\u9AA4\u660E\u7EC6", {
              type: "error"
            }), N("completed", b.data);
          } catch (b) {
            w.value = L(b, "\u6267\u884C\u5B89\u5168\u5347\u7EA7\u5931\u8D25");
          } finally {
            y.value = false;
          }
        });
      }
      return pe(() => {
        var _a;
        return [
          p.visible,
          (_a = p.service) == null ? void 0 : _a.id
        ];
      }, ([e, a]) => {
        e && a && X();
      }), (e, a) => {
        var _a, _b;
        const v = d("el-tag"), x = d("el-descriptions-item"), b = d("el-descriptions"), H = d("el-button"), le = d("el-upload"), ae = d("el-progress"), E = d("el-alert"), se = d("el-input"), T = d("el-form-item"), Z = d("el-radio-button"), oe = d("el-radio-group"), J = d("el-switch"), re = d("el-form"), ne = d("el-timeline-item"), ie = d("el-timeline"), D = d("el-table-column"), ue = d("el-table"), de = d("el-drawer");
        return r(), g(de, {
          modelValue: O.value,
          "onUpdate:modelValue": a[8] || (a[8] = (l) => O.value = l),
          title: `\u5B89\u5168\u5347\u7EA7 \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "720px",
          "destroy-on-close": ""
        }, {
          default: s(() => {
            var _a2, _b2;
            return [
              e.service ? (r(), _("div", be, [
                o(b, {
                  column: 2,
                  border: "",
                  size: "small"
                }, {
                  default: s(() => [
                    o(x, {
                      label: "\u670D\u52A1/\u9879\u76EE\u540D"
                    }, {
                      default: s(() => [
                        t("span", xe, n(e.service.serviceName), 1),
                        M.value ? (r(), g(v, {
                          key: 0,
                          size: "small",
                          type: "primary",
                          effect: "light",
                          class: "ml-2"
                        }, {
                          default: s(() => [
                            i(" Web / \u76EE\u5F55\u53D1\u5E03 ")
                          ]),
                          _: 1
                        })) : f("", true)
                      ]),
                      _: 1
                    }),
                    o(x, {
                      label: "\u5F53\u524D\u7248\u672C"
                    }, {
                      default: s(() => [
                        i(n(e.service.currentVersion || "-"), 1)
                      ]),
                      _: 1
                    }),
                    M.value ? f("", true) : (r(), _(C, {
                      key: 0
                    }, [
                      o(x, {
                        label: "\u505C\u670D\u8D85\u65F6"
                      }, {
                        default: s(() => {
                          var _a3;
                          return [
                            i(n((_a3 = e.service.stopTimeoutSeconds) != null ? _a3 : 30) + " \u79D2 ", 1)
                          ];
                        }),
                        _: 1
                      }),
                      o(x, {
                        label: "\u5065\u5EB7\u89C2\u5BDF\u7A97\u53E3"
                      }, {
                        default: s(() => {
                          var _a3;
                          return [
                            i(n((_a3 = e.service.healthCheckSeconds) != null ? _a3 : 15) + " \u79D2 ", 1)
                          ];
                        }),
                        _: 1
                      })
                    ], 64))
                  ]),
                  _: 1
                }),
                t("div", he, [
                  t("div", ke, [
                    we,
                    o(H, {
                      size: "small",
                      type: "primary",
                      plain: "",
                      loading: U.value,
                      disabled: y.value,
                      onClick: a[0] || (a[0] = (l) => R.value = true)
                    }, {
                      default: s(() => [
                        i(" \u4ECE\u8001\u76EE\u5F55\u9009\u62E9 ")
                      ]),
                      _: 1
                    }, 8, [
                      "loading",
                      "disabled"
                    ])
                  ]),
                  t("div", Ve, [
                    (r(true), _(C, null, A(S.value, (l) => (r(), g(v, {
                      key: l,
                      size: "small",
                      type: "success",
                      effect: "light"
                    }, {
                      default: s(() => [
                        i(n(l), 1)
                      ]),
                      _: 2
                    }, 1024))), 128)),
                    S.value.length === 0 ? (r(), _("span", Pe, " \u6682\u672A\u914D\u7F6E\u4FDD\u7559\u767D\u540D\u5355\uFF08\u70B9\u51FB\u53F3\u4FA7\u300C\u4ECE\u8001\u76EE\u5F55\u9009\u62E9\u300D\u52FE\u9009\u9700\u4FDD\u62A4\u7684\u76EE\u5F55\u4E0E\u6587\u4EF6\uFF09 ")) : f("", true)
                  ])
                ]),
                o(_e, {
                  visible: R.value,
                  "onUpdate:visible": a[1] || (a[1] = (l) => R.value = l),
                  "service-id": e.service.id,
                  "model-value": S.value,
                  title: "\u4ECE\u8001\u7A0B\u5E8F\u76EE\u5F55\u9009\u62E9\u4E0D\u66FF\u6362 / \u4E0D\u5220\u9664\u7684\u76EE\u5F55\u548C\u6587\u4EF6",
                  onConfirm: Y
                }, null, 8, [
                  "visible",
                  "service-id",
                  "model-value"
                ]),
                t("div", $e, [
                  ze,
                  o(le, {
                    drag: "",
                    action: "",
                    accept: ".zip",
                    "show-file-list": false,
                    disabled: V.value || y.value,
                    "http-request": ee
                  }, {
                    default: s(() => [
                      Se
                    ]),
                    _: 1
                  }, 8, [
                    "disabled"
                  ]),
                  V.value || h.value > 0 && h.value < 100 ? (r(), g(ae, {
                    key: 0,
                    percentage: h.value,
                    "stroke-width": 8
                  }, null, 8, [
                    "percentage"
                  ])) : f("", true),
                  k.value ? (r(), g(E, {
                    key: 1,
                    type: "error",
                    "show-icon": "",
                    title: k.value,
                    onClose: a[2] || (a[2] = (l) => k.value = "")
                  }, null, 8, [
                    "title"
                  ])) : f("", true),
                  c.value ? (r(), _("div", Be, [
                    t("div", Fe, [
                      t("span", Te, " \u9884\u68C0\u901A\u8FC7\uFF1A" + n(c.value.fileName), 1),
                      o(v, {
                        size: "small",
                        type: "success"
                      }, {
                        default: s(() => [
                          i(n(I(c.value.sizeBytes)) + " \xB7 " + n(c.value.entryCount) + " \u6761\u76EE ", 1)
                        ]),
                        _: 1
                      })
                    ]),
                    t("div", Ce, [
                      i(" SHA256\uFF1A"),
                      t("code", Ne, n(c.value.sha256), 1)
                    ]),
                    t("div", Re, [
                      Ue,
                      (r(true), _(C, null, A(c.value.topLevelEntries.slice(0, 12), (l) => (r(), g(v, {
                        key: l,
                        size: "small",
                        effect: "plain"
                      }, {
                        default: s(() => [
                          i(n(l), 1)
                        ]),
                        _: 2
                      }, 1024))), 128)),
                      c.value.topLevelEntries.length > 12 ? (r(), _("span", Me, " \u7B49\u5171 " + n(c.value.topLevelEntries.length) + " \u9879 ", 1)) : f("", true)
                    ]),
                    c.value.suggestedStripTopLevel ? (r(), _("div", Le, " \u63D0\u793A\uFF1A\u68C0\u6D4B\u5230\u538B\u7F29\u5305\u6240\u6709\u6587\u4EF6\u5305\u88F9\u5728\u5355\u4E00\u9876\u5C42\u76EE\u5F55\u300C" + n(c.value.topLevelEntries[0]) + "\u300D\u4E0B\uFF0C\u5DF2\u81EA\u52A8\u5EFA\u8BAE\u5F00\u542F\u9876\u5C42\u76EE\u5F55\u5265\u79BB\u3002 ", 1)) : f("", true)
                  ])) : f("", true)
                ]),
                t("div", Ee, [
                  De,
                  o(re, {
                    "label-width": "140px",
                    size: "small"
                  }, {
                    default: s(() => [
                      o(T, {
                        label: "\u76EE\u6807\u7248\u672C\u53F7"
                      }, {
                        default: s(() => [
                          o(se, {
                            modelValue: P.value,
                            "onUpdate:modelValue": a[3] || (a[3] = (l) => P.value = l),
                            placeholder: "\u4F8B\u5982 v2.1.0\uFF08\u53EF\u9009\uFF0C\u5347\u7EA7\u6210\u529F\u540E\u66F4\u65B0\u670D\u52A1\u5F53\u524D\u7248\u672C\uFF09",
                            maxlength: "64",
                            clearable: "",
                            disabled: y.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ])
                        ]),
                        _: 1
                      }),
                      o(T, {
                        label: "\u6587\u4EF6\u66FF\u6362\u65B9\u5F0F"
                      }, {
                        default: s(() => [
                          o(oe, {
                            modelValue: $.value,
                            "onUpdate:modelValue": a[4] || (a[4] = (l) => $.value = l),
                            disabled: y.value
                          }, {
                            default: s(() => [
                              o(Z, {
                                value: false
                              }, {
                                default: s(() => [
                                  i("\u955C\u50CF\u66FF\u6362\uFF08\u63A8\u8350\uFF09")
                                ]),
                                _: 1
                              }),
                              o(Z, {
                                value: true
                              }, {
                                default: s(() => [
                                  i("\u4EC5\u589E\u91CF\u8986\u76D6")
                                ]),
                                _: 1
                              })
                            ]),
                            _: 1
                          }, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          t("div", Ae, n($.value ? "\u53EA\u8986\u76D6/\u65B0\u589E\u538B\u7F29\u5305\u5185\u7684\u6587\u4EF6\uFF0C\u7EDD\u4E0D\u5220\u9664\u8001\u76EE\u5F55\u4E2D\u7684\u5176\u4ED6\u6587\u4EF6\uFF08\u9002\u5408\u5C40\u90E8\u8865\u4E01/\u589E\u91CF\u66F4\u65B0\uFF09" : "\u6309\u65B0\u5305\u5B8C\u6574\u540C\u6B65\u76EE\u5F55\uFF0C\u6E05\u7406\u65E7\u6587\u4EF6\u4F46\u4E25\u683C\u4FDD\u62A4\u4E0A\u65B9\u4FDD\u7559\u767D\u540D\u5355\u4E2D\u7684\u76EE\u5F55\u4E0E\u6587\u4EF6"), 1)
                        ]),
                        _: 1
                      }),
                      o(T, {
                        label: "\u5265\u79BB\u5355\u5C42\u9876\u5C42\u76EE\u5F55"
                      }, {
                        default: s(() => [
                          o(J, {
                            modelValue: B.value,
                            "onUpdate:modelValue": a[5] || (a[5] = (l) => B.value = l),
                            disabled: y.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          Oe
                        ]),
                        _: 1
                      }),
                      o(T, {
                        label: "\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA"
                      }, {
                        default: s(() => [
                          o(J, {
                            modelValue: F.value,
                            "onUpdate:modelValue": a[6] || (a[6] = (l) => F.value = l),
                            disabled: y.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          je
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  t("div", We, [
                    o(H, {
                      type: "primary",
                      loading: y.value,
                      disabled: !c.value || V.value,
                      onClick: te
                    }, {
                      default: s(() => [
                        i(" \u5F00\u59CB\u5B89\u5168\u5347\u7EA7 ")
                      ]),
                      _: 1
                    }, 8, [
                      "loading",
                      "disabled"
                    ])
                  ]),
                  w.value ? (r(), g(E, {
                    key: 0,
                    type: "error",
                    "show-icon": "",
                    title: w.value,
                    onClose: a[7] || (a[7] = (l) => w.value = "")
                  }, null, 8, [
                    "title"
                  ])) : f("", true)
                ]),
                u.value ? (r(), _("div", qe, [
                  t("div", He, [
                    Ze,
                    t("div", Je, [
                      o(v, {
                        type: (_b2 = (_a2 = j[u.value.status]) == null ? void 0 : _a2.type) != null ? _b2 : "info",
                        size: "small"
                      }, {
                        default: s(() => {
                          var _a3, _b3;
                          return [
                            i(n((_b3 = (_a3 = j[u.value.status]) == null ? void 0 : _a3.label) != null ? _b3 : u.value.status), 1)
                          ];
                        }),
                        _: 1
                      }, 8, [
                        "type"
                      ]),
                      u.value.autoRolledBack ? (r(), g(v, {
                        key: 0,
                        size: "small",
                        type: "warning"
                      }, {
                        default: s(() => [
                          i(" \u5DF2\u89E6\u53D1\u81EA\u52A8\u56DE\u6EDA ")
                        ]),
                        _: 1
                      })) : f("", true),
                      t("span", Ke, " \u8017\u65F6 " + n(W(u.value.durationMs)), 1)
                    ])
                  ]),
                  u.value.errorMessage ? (r(), g(E, {
                    key: 0,
                    type: u.value.autoRolledBack ? "warning" : "error",
                    "show-icon": "",
                    closable: false,
                    title: u.value.errorMessage
                  }, null, 8, [
                    "type",
                    "title"
                  ])) : f("", true),
                  u.value.backupPath ? (r(), _("div", Qe, [
                    i(" \u672C\u6B21\u65E5\u671F\u5907\u4EFD\u76EE\u5F55\uFF1A"),
                    t("code", Ge, n(u.value.backupPath), 1)
                  ])) : f("", true),
                  t("div", null, [
                    Ie,
                    o(ie, null, {
                      default: s(() => [
                        (r(true), _(C, null, A(u.value.steps, (l, ce) => (r(), g(ne, {
                          key: ce,
                          type: l.isSuccess ? "success" : "danger",
                          timestamp: `${l.startedAt} \xB7 ${W(l.durationMs)}`
                        }, {
                          default: s(() => [
                            t("div", Xe, [
                              t("span", null, n(l.stepName), 1),
                              o(v, {
                                size: "small",
                                effect: "plain",
                                class: "ml-1.5"
                              }, {
                                default: s(() => [
                                  i(n(l.stage), 1)
                                ]),
                                _: 2
                              }, 1024)
                            ]),
                            t("div", Ye, n(l.message), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type",
                          "timestamp"
                        ]))), 128))
                      ]),
                      _: 1
                    })
                  ]),
                  t("div", null, [
                    t("div", et, " \u4FDD\u7559\u767D\u540D\u5355\u8DF3\u8FC7\u4E0E .new \u53C2\u8003\u6E05\u5355\uFF08\u5171 " + n(u.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    u.value.skippedFiles.length > 0 ? (r(), g(ue, {
                      key: 0,
                      data: u.value.skippedFiles,
                      size: "small",
                      border: ""
                    }, {
                      default: s(() => [
                        o(D, {
                          label: "\u73B0\u7F51\u4FDD\u7559\u6587\u4EF6",
                          prop: "relativePath",
                          "min-width": "180"
                        }),
                        o(D, {
                          label: "\u5904\u7406\u52A8\u4F5C",
                          width: "160"
                        }, {
                          default: s(({ row: l }) => [
                            o(v, {
                              type: q(l.action).type,
                              size: "small"
                            }, {
                              default: s(() => [
                                i(n(q(l.action).label), 1)
                              ]),
                              _: 2
                            }, 1032, [
                              "type"
                            ])
                          ]),
                          _: 1
                        }),
                        o(D, {
                          label: "\u65B0\u7248\u672C\u53C2\u8003\u6587\u4EF6 (.new)",
                          prop: "newFileRelativePath",
                          "min-width": "180"
                        }, {
                          default: s(({ row: l }) => [
                            l.newFileRelativePath ? (r(), _("code", tt, n(l.newFileRelativePath), 1)) : (r(), _("span", lt, "-"))
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "data"
                    ])) : (r(), _("div", at, " \u672C\u6B21\u5347\u7EA7\u5305\u672A\u547D\u4E2D\u9700\u8981\u4FDD\u7559\u8DF3\u8FC7\u7684\u73B0\u7F51\u6587\u4EF6\u3002 "))
                  ])
                ])) : f("", true)
              ])) : f("", true)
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
  it as _,
  __tla
};
