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
import { d as ae, v as se, q as f, J as oe, r as p, o as s, h as g, i as a, c as v, b as o, f as t, U as n, g as c, Q as R, R as T, V as m, aA as S, aP as re, __tla as __tla_0 } from "./index-jC7VGbWw.js";
import { u as ne, e as ie, __tla as __tla_1 } from "./upgrade-PT1UkeWX.js";
let Qe;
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
  })()
]).then(() => __async(void 0, null, function* () {
  let ue, de, ce, pe, ve, me, _e, fe, ge, ye, be, xe, he, ke, we, Ve, Be, ze, Se, Pe, $e, Fe, Ne, Re, Te, Ce, Le, Ue, Ee, Me, Ae, De, je, qe, He, Oe, Ze;
  ue = {
    key: 0,
    class: "flex flex-col gap-4"
  };
  de = {
    class: "font-mono font-medium"
  };
  ce = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3"
  };
  pe = t("div", {
    class: "text-xs font-medium text-gray-600 dark:text-gray-300 mb-2"
  }, [
    c(" \u5F53\u524D\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355\uFF08\u73B0\u7F51\u5DF2\u5B58\u5728\u6587\u4EF6\u7EDD\u4E0D\u8986\u76D6\uFF0C\u65B0\u5305\u540C\u540D\u6587\u4EF6\u81EA\u52A8\u53E6\u5B58\u4E3A "),
    t("code", null, ".new"),
    c("\uFF09 ")
  ], -1);
  ve = {
    class: "flex flex-wrap gap-1.5"
  };
  me = {
    key: 0,
    class: "text-xs text-gray-400"
  };
  _e = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  fe = t("div", {
    class: "text-sm font-medium"
  }, "1. \u4E0A\u4F20 .zip \u5347\u7EA7\u5305\u5E76\u6267\u884C\u5B89\u5168\u9884\u68C0", -1);
  ge = t("div", {
    class: "py-2"
  }, [
    t("div", {
      class: "text-sm text-gray-600 dark:text-gray-300"
    }, [
      c(" \u5C06 "),
      t("strong", null, ".zip"),
      c(" \u5347\u7EA7\u5305\u62D6\u62FD\u5230\u6B64\u5904\uFF0C\u6216 "),
      t("span", {
        class: "text-blue-500"
      }, "\u70B9\u51FB\u9009\u62E9\u6587\u4EF6")
    ]),
    t("div", {
      class: "text-xs text-gray-400 mt-1"
    }, " \u670D\u52A1\u7AEF\u5B9E\u65F6\u6267\u884C ZipSlip / ZipBomb / \u7B26\u53F7\u94FE\u63A5 / \u5927\u5C0F\u5199\u51B2\u7A81\u5B89\u5168\u9884\u68C0\u5E76\u8BA1\u7B97 SHA256 ")
  ], -1);
  ye = {
    key: 2,
    class: "bg-green-50 dark:bg-green-900/20 border border-green-200 dark:border-green-800 rounded p-3 text-xs flex flex-col gap-1.5"
  };
  be = {
    class: "flex items-center justify-between gap-2"
  };
  xe = {
    class: "font-medium text-green-700 dark:text-green-300"
  };
  he = {
    class: "text-gray-600 dark:text-gray-300 break-all"
  };
  ke = {
    class: "font-mono"
  };
  we = {
    class: "flex flex-wrap items-center gap-1 mt-0.5"
  };
  Ve = t("span", {
    class: "text-gray-500"
  }, "\u9876\u5C42\u6761\u76EE\u9884\u89C8\uFF1A", -1);
  Be = {
    key: 0,
    class: "text-gray-400"
  };
  ze = {
    key: 0,
    class: "text-amber-600 dark:text-amber-400 mt-0.5"
  };
  Se = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  Pe = t("div", {
    class: "text-sm font-medium"
  }, "2. \u914D\u7F6E\u5347\u7EA7\u53C2\u6570", -1);
  $e = t("span", {
    class: "text-xs text-gray-400 ml-2"
  }, " \u4EC5\u5F53\u5305\u5185\u5168\u90E8\u5185\u5BB9\u4F4D\u4E8E\u552F\u4E00\u9876\u5C42\u6587\u4EF6\u5939\u4E0B\u65F6\u5265\u79BB\u8BE5\u5C42 ", -1);
  Fe = t("span", {
    class: "text-xs text-gray-400 ml-2"
  }, " \u542F\u52A8\u5931\u8D25\u6216\u5065\u5EB7\u89C2\u5BDF\u671F\u5D29\u6E83\u65F6\u81EA\u52A8\u4F7F\u7528\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u6062\u590D ", -1);
  Ne = {
    class: "flex justify-end"
  };
  Re = {
    key: 0,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  Te = {
    class: "flex items-center justify-between gap-2"
  };
  Ce = t("div", {
    class: "text-sm font-medium"
  }, "3. \u5347\u7EA7\u6267\u884C\u7ED3\u679C", -1);
  Le = {
    class: "flex items-center gap-2"
  };
  Ue = {
    class: "text-xs text-gray-500"
  };
  Ee = {
    key: 1,
    class: "text-xs text-gray-500 break-all"
  };
  Me = {
    class: "font-mono"
  };
  Ae = t("div", {
    class: "text-xs font-medium text-gray-500 mb-2"
  }, "\u9636\u6BB5\u6B65\u9AA4\u65F6\u95F4\u8F74", -1);
  De = {
    class: "text-xs font-medium"
  };
  je = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  qe = {
    class: "text-xs font-medium text-gray-500 mb-2"
  };
  He = {
    key: 0,
    class: "font-mono text-xs"
  };
  Oe = {
    key: 1,
    class: "text-gray-400"
  };
  Ze = {
    key: 1,
    class: "text-xs text-gray-400"
  };
  Qe = ae({
    __name: "UpgradeDrawer",
    props: {
      visible: {
        type: Boolean
      },
      service: {}
    },
    emits: [
      "update:visible",
      "completed"
    ],
    setup(j, { emit: q }) {
      const _ = j, C = q, L = se({
        get: () => _.visible,
        set: (e) => C("update:visible", e)
      }), w = f(false), b = f(0), x = f(""), u = f(null), V = f(""), B = f(false), z = f(true), y = f(false), h = f(""), i = f(null), U = {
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
      function H(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function E(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function M(e, r) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (e == null ? void 0 : e.message) || r;
      }
      function A(e) {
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
      function O() {
        var _a, _b;
        w.value = false, b.value = 0, x.value = "", u.value = null, V.value = "", B.value = false, z.value = (_b = (_a = _.service) == null ? void 0 : _a.autoRollbackOnFail) != null ? _b : true, y.value = false, h.value = "", i.value = null;
      }
      function Z(e) {
        return __async(this, null, function* () {
          if (!_.service) return;
          const r = e.file;
          if (!r.name.toLowerCase().endsWith(".zip")) {
            x.value = "\u4EC5\u652F\u6301\u4E0A\u4F20 .zip \u683C\u5F0F\u7684\u5347\u7EA7\u5305\u6587\u4EF6\u3002";
            return;
          }
          w.value = true, b.value = 0, x.value = "", u.value = null, i.value = null, h.value = "";
          try {
            const d = yield ne(_.service.id, r, (P) => {
              b.value = P;
            });
            u.value = d.data, b.value = 100, B.value = d.data.suggestedStripTopLevel, S("\u5347\u7EA7\u5305\u4E0A\u4F20\u4E0E\u5B89\u5168\u9884\u68C0\u901A\u8FC7", {
              type: "success"
            });
          } catch (d) {
            x.value = M(d, "\u5347\u7EA7\u5305\u4E0A\u4F20\u6216\u5B89\u5168\u9884\u68C0\u5931\u8D25"), u.value = null;
          } finally {
            w.value = false;
          }
        });
      }
      function J() {
        return __async(this, null, function* () {
          if (!_.service || !u.value) return;
          const e = V.value.trim() ? `\u76EE\u6807\u7248\u672C\uFF1A${V.value.trim()}\uFF0C` : "", r = z.value ? "\u542F\u52A8\u6216\u5065\u5EB7\u89C2\u5BDF\u5931\u8D25\u5C06\u81EA\u52A8\u56DE\u6EDA\u81F3\u672C\u6B21\u65E5\u671F\u5907\u4EFD\u3002" : "\u5DF2\u5173\u95ED\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA\uFF0C\u8BF7\u6CE8\u610F\u98CE\u9669\u3002";
          try {
            yield re.confirm(`\u786E\u5B9A\u5BF9\u670D\u52A1\u300C${_.service.serviceName}\u300D\u6267\u884C\u5B89\u5168\u5347\u7EA7\u5417\uFF1F${e}\u5C06\u4F9D\u6B21\u6267\u884C\u505C\u670D\u3001\u65E5\u671F\u5907\u4EFD\u3001\u4FDD\u7559\u767D\u540D\u5355\u5DEE\u5F02\u90E8\u7F72\u3001\u542F\u52A8\u4E0E\u5065\u5EB7\u89C2\u5BDF\u3002${r}`, "\u786E\u8BA4\u5F00\u59CB\u5B89\u5168\u5347\u7EA7", {
              confirmButtonText: "\u786E\u8BA4\u5F00\u59CB\u5347\u7EA7",
              cancelButtonText: "\u53D6\u6D88",
              type: "warning"
            });
          } catch (e2) {
            return;
          }
          y.value = true, h.value = "", i.value = null;
          try {
            const d = yield ie(_.service.id, {
              packageToken: u.value.packageToken,
              targetVersion: V.value.trim() || void 0,
              stripTopLevelDirectory: B.value,
              autoRollbackOnFail: z.value
            });
            i.value = d.data, d.data.status === "Succeeded" ? S(`\u670D\u52A1\u300C${_.service.serviceName}\u300D\u5347\u7EA7\u6210\u529F`, {
              type: "success"
            }) : d.data.status === "RolledBack" ? S("\u5347\u7EA7\u5065\u5EB7\u68C0\u67E5\u672A\u901A\u8FC7\uFF0C\u5DF2\u81EA\u52A8\u56DE\u6EDA\u5E76\u6062\u590D\u65E7\u7248\u672C\u8FD0\u884C", {
              type: "warning"
            }) : S(d.data.errorMessage || "\u5347\u7EA7\u6267\u884C\u5931\u8D25\uFF0C\u8BF7\u67E5\u770B\u6B65\u9AA4\u660E\u7EC6", {
              type: "error"
            }), C("completed", d.data);
          } catch (d) {
            h.value = M(d, "\u6267\u884C\u5B89\u5168\u5347\u7EA7\u5931\u8D25");
          } finally {
            y.value = false;
          }
        });
      }
      return oe(() => {
        var _a;
        return [
          _.visible,
          (_a = _.service) == null ? void 0 : _a.id
        ];
      }, ([e, r]) => {
        e && r && O();
      }), (e, r) => {
        var _a, _b;
        const d = p("el-descriptions-item"), P = p("el-descriptions"), k = p("el-tag"), K = p("el-upload"), Q = p("el-progress"), $ = p("el-alert"), W = p("el-input"), F = p("el-form-item"), D = p("el-switch"), G = p("el-form"), I = p("el-button"), X = p("el-timeline-item"), Y = p("el-timeline"), N = p("el-table-column"), ee = p("el-table"), te = p("el-drawer");
        return s(), g(te, {
          modelValue: L.value,
          "onUpdate:modelValue": r[5] || (r[5] = (l) => L.value = l),
          title: `\u5B89\u5168\u5347\u7EA7 \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "720px",
          "destroy-on-close": ""
        }, {
          default: a(() => {
            var _a2, _b2;
            return [
              e.service ? (s(), v("div", ue, [
                o(P, {
                  column: 2,
                  border: "",
                  size: "small"
                }, {
                  default: a(() => [
                    o(d, {
                      label: "\u670D\u52A1\u540D"
                    }, {
                      default: a(() => [
                        t("span", de, n(e.service.serviceName), 1)
                      ]),
                      _: 1
                    }),
                    o(d, {
                      label: "\u5F53\u524D\u7248\u672C"
                    }, {
                      default: a(() => [
                        c(n(e.service.currentVersion || "-"), 1)
                      ]),
                      _: 1
                    }),
                    o(d, {
                      label: "\u505C\u670D\u8D85\u65F6"
                    }, {
                      default: a(() => {
                        var _a3;
                        return [
                          c(n((_a3 = e.service.stopTimeoutSeconds) != null ? _a3 : 30) + " \u79D2 ", 1)
                        ];
                      }),
                      _: 1
                    }),
                    o(d, {
                      label: "\u5065\u5EB7\u89C2\u5BDF\u7A97\u53E3"
                    }, {
                      default: a(() => {
                        var _a3;
                        return [
                          c(n((_a3 = e.service.healthCheckSeconds) != null ? _a3 : 15) + " \u79D2 ", 1)
                        ];
                      }),
                      _: 1
                    })
                  ]),
                  _: 1
                }),
                t("div", ce, [
                  pe,
                  t("div", ve, [
                    (s(true), v(R, null, T(e.service.preservePatterns || [], (l) => (s(), g(k, {
                      key: l,
                      size: "small",
                      type: "success",
                      effect: "light"
                    }, {
                      default: a(() => [
                        c(n(l), 1)
                      ]),
                      _: 2
                    }, 1024))), 128)),
                    !e.service.preservePatterns || e.service.preservePatterns.length === 0 ? (s(), v("span", me, " \u9ED8\u8BA4\u4FDD\u7559\u89C4\u5219\uFF08appsettings.json / appsettings.*.json / logs/** / data/**\uFF09 ")) : m("", true)
                  ])
                ]),
                t("div", _e, [
                  fe,
                  o(K, {
                    drag: "",
                    action: "",
                    accept: ".zip",
                    "show-file-list": false,
                    disabled: w.value || y.value,
                    "http-request": Z
                  }, {
                    default: a(() => [
                      ge
                    ]),
                    _: 1
                  }, 8, [
                    "disabled"
                  ]),
                  w.value || b.value > 0 && b.value < 100 ? (s(), g(Q, {
                    key: 0,
                    percentage: b.value,
                    "stroke-width": 8
                  }, null, 8, [
                    "percentage"
                  ])) : m("", true),
                  x.value ? (s(), g($, {
                    key: 1,
                    type: "error",
                    "show-icon": "",
                    title: x.value,
                    onClose: r[0] || (r[0] = (l) => x.value = "")
                  }, null, 8, [
                    "title"
                  ])) : m("", true),
                  u.value ? (s(), v("div", ye, [
                    t("div", be, [
                      t("span", xe, " \u9884\u68C0\u901A\u8FC7\uFF1A" + n(u.value.fileName), 1),
                      o(k, {
                        size: "small",
                        type: "success"
                      }, {
                        default: a(() => [
                          c(n(H(u.value.sizeBytes)) + " \xB7 " + n(u.value.entryCount) + " \u6761\u76EE ", 1)
                        ]),
                        _: 1
                      })
                    ]),
                    t("div", he, [
                      c(" SHA256\uFF1A"),
                      t("code", ke, n(u.value.sha256), 1)
                    ]),
                    t("div", we, [
                      Ve,
                      (s(true), v(R, null, T(u.value.topLevelEntries.slice(0, 12), (l) => (s(), g(k, {
                        key: l,
                        size: "small",
                        effect: "plain"
                      }, {
                        default: a(() => [
                          c(n(l), 1)
                        ]),
                        _: 2
                      }, 1024))), 128)),
                      u.value.topLevelEntries.length > 12 ? (s(), v("span", Be, " \u7B49\u5171 " + n(u.value.topLevelEntries.length) + " \u9879 ", 1)) : m("", true)
                    ]),
                    u.value.suggestedStripTopLevel ? (s(), v("div", ze, " \u63D0\u793A\uFF1A\u68C0\u6D4B\u5230\u538B\u7F29\u5305\u6240\u6709\u6587\u4EF6\u5305\u88F9\u5728\u5355\u4E00\u9876\u5C42\u76EE\u5F55\u300C" + n(u.value.topLevelEntries[0]) + "\u300D\u4E0B\uFF0C\u5DF2\u81EA\u52A8\u5EFA\u8BAE\u5F00\u542F\u9876\u5C42\u76EE\u5F55\u5265\u79BB\u3002 ", 1)) : m("", true)
                  ])) : m("", true)
                ]),
                t("div", Se, [
                  Pe,
                  o(G, {
                    "label-width": "140px",
                    size: "small"
                  }, {
                    default: a(() => [
                      o(F, {
                        label: "\u76EE\u6807\u7248\u672C\u53F7"
                      }, {
                        default: a(() => [
                          o(W, {
                            modelValue: V.value,
                            "onUpdate:modelValue": r[1] || (r[1] = (l) => V.value = l),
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
                      o(F, {
                        label: "\u5265\u79BB\u5355\u5C42\u9876\u5C42\u76EE\u5F55"
                      }, {
                        default: a(() => [
                          o(D, {
                            modelValue: B.value,
                            "onUpdate:modelValue": r[2] || (r[2] = (l) => B.value = l),
                            disabled: y.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          $e
                        ]),
                        _: 1
                      }),
                      o(F, {
                        label: "\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA"
                      }, {
                        default: a(() => [
                          o(D, {
                            modelValue: z.value,
                            "onUpdate:modelValue": r[3] || (r[3] = (l) => z.value = l),
                            disabled: y.value
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ]),
                          Fe
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  t("div", Ne, [
                    o(I, {
                      type: "primary",
                      loading: y.value,
                      disabled: !u.value || w.value,
                      onClick: J
                    }, {
                      default: a(() => [
                        c(" \u5F00\u59CB\u5B89\u5168\u5347\u7EA7 ")
                      ]),
                      _: 1
                    }, 8, [
                      "loading",
                      "disabled"
                    ])
                  ]),
                  h.value ? (s(), g($, {
                    key: 0,
                    type: "error",
                    "show-icon": "",
                    title: h.value,
                    onClose: r[4] || (r[4] = (l) => h.value = "")
                  }, null, 8, [
                    "title"
                  ])) : m("", true)
                ]),
                i.value ? (s(), v("div", Re, [
                  t("div", Te, [
                    Ce,
                    t("div", Le, [
                      o(k, {
                        type: (_b2 = (_a2 = U[i.value.status]) == null ? void 0 : _a2.type) != null ? _b2 : "info",
                        size: "small"
                      }, {
                        default: a(() => {
                          var _a3, _b3;
                          return [
                            c(n((_b3 = (_a3 = U[i.value.status]) == null ? void 0 : _a3.label) != null ? _b3 : i.value.status), 1)
                          ];
                        }),
                        _: 1
                      }, 8, [
                        "type"
                      ]),
                      i.value.autoRolledBack ? (s(), g(k, {
                        key: 0,
                        size: "small",
                        type: "warning"
                      }, {
                        default: a(() => [
                          c(" \u5DF2\u89E6\u53D1\u81EA\u52A8\u56DE\u6EDA ")
                        ]),
                        _: 1
                      })) : m("", true),
                      t("span", Ue, " \u8017\u65F6 " + n(E(i.value.durationMs)), 1)
                    ])
                  ]),
                  i.value.errorMessage ? (s(), g($, {
                    key: 0,
                    type: i.value.autoRolledBack ? "warning" : "error",
                    "show-icon": "",
                    closable: false,
                    title: i.value.errorMessage
                  }, null, 8, [
                    "type",
                    "title"
                  ])) : m("", true),
                  i.value.backupPath ? (s(), v("div", Ee, [
                    c(" \u672C\u6B21\u65E5\u671F\u5907\u4EFD\u76EE\u5F55\uFF1A"),
                    t("code", Me, n(i.value.backupPath), 1)
                  ])) : m("", true),
                  t("div", null, [
                    Ae,
                    o(Y, null, {
                      default: a(() => [
                        (s(true), v(R, null, T(i.value.steps, (l, le) => (s(), g(X, {
                          key: le,
                          type: l.isSuccess ? "success" : "danger",
                          timestamp: `${l.startedAt} \xB7 ${E(l.durationMs)}`
                        }, {
                          default: a(() => [
                            t("div", De, [
                              t("span", null, n(l.stepName), 1),
                              o(k, {
                                size: "small",
                                effect: "plain",
                                class: "ml-1.5"
                              }, {
                                default: a(() => [
                                  c(n(l.stage), 1)
                                ]),
                                _: 2
                              }, 1024)
                            ]),
                            t("div", je, n(l.message), 1)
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
                    t("div", qe, " \u4FDD\u7559\u767D\u540D\u5355\u8DF3\u8FC7\u4E0E .new \u53C2\u8003\u6E05\u5355\uFF08\u5171 " + n(i.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    i.value.skippedFiles.length > 0 ? (s(), g(ee, {
                      key: 0,
                      data: i.value.skippedFiles,
                      size: "small",
                      border: ""
                    }, {
                      default: a(() => [
                        o(N, {
                          label: "\u73B0\u7F51\u4FDD\u7559\u6587\u4EF6",
                          prop: "relativePath",
                          "min-width": "180"
                        }),
                        o(N, {
                          label: "\u5904\u7406\u52A8\u4F5C",
                          width: "160"
                        }, {
                          default: a(({ row: l }) => [
                            o(k, {
                              type: A(l.action).type,
                              size: "small"
                            }, {
                              default: a(() => [
                                c(n(A(l.action).label), 1)
                              ]),
                              _: 2
                            }, 1032, [
                              "type"
                            ])
                          ]),
                          _: 1
                        }),
                        o(N, {
                          label: "\u65B0\u7248\u672C\u53C2\u8003\u6587\u4EF6 (.new)",
                          prop: "newFileRelativePath",
                          "min-width": "180"
                        }, {
                          default: a(({ row: l }) => [
                            l.newFileRelativePath ? (s(), v("code", He, n(l.newFileRelativePath), 1)) : (s(), v("span", Oe, "-"))
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "data"
                    ])) : (s(), v("div", Ze, " \u672C\u6B21\u5347\u7EA7\u5305\u672A\u547D\u4E2D\u9700\u8981\u4FDD\u7559\u8DF3\u8FC7\u7684\u73B0\u7F51\u6587\u4EF6\u3002 "))
                  ])
                ])) : m("", true)
              ])) : m("", true)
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
  Qe as _,
  __tla
};
