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
import { d as J, v as K, q as m, J as L, r as c, j as Q, o as n, h as _, i as a, c as k, f as s, g as v, U as r, b as l, e as G, V as b, w as O, Q as W, R as X, aP as Y, aA as A, __tla as __tla_0 } from "./index-jC7VGbWw.js";
import { u as Z, __tla as __tla_1 } from "./hooks-DDqK26S9.js";
import { b as ee, r as te, __tla as __tla_2 } from "./upgrade-PT1UkeWX.js";
let we;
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
  })()
]).then(() => __async(void 0, null, function* () {
  let ae, le, se, ie, oe, re, ne, de, ce, ue, pe, ve, me, _e, fe, ge, ye, be, he;
  ae = {
    key: 0,
    class: "flex flex-col gap-4"
  };
  le = {
    class: "flex flex-wrap items-center justify-between gap-2 p-3 rounded border border-gray-200 dark:border-gray-700 bg-gray-50 dark:bg-gray-800/50"
  };
  se = {
    class: "flex flex-col gap-1"
  };
  ie = {
    class: "text-xs text-gray-500"
  };
  oe = {
    class: "font-mono"
  };
  re = s("span", {
    class: "text-xs"
  }, " \u540C\u65F6\u8FD8\u539F\u4FDD\u7559\u914D\u7F6E\u6587\u4EF6\uFF08\u9ED8\u8BA4\u4E0D\u8FD8\u539F\u4EE5\u4FDD\u62A4\u73B0\u7F51 appsettings / logs / data\uFF09 ", -1);
  ne = {
    class: "font-mono font-medium"
  };
  de = [
    "title"
  ];
  ce = {
    key: 1,
    class: "text-gray-400"
  };
  ue = {
    class: "text-[11px] text-gray-400"
  };
  pe = {
    key: 2,
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  ve = {
    class: "flex items-center justify-between gap-2"
  };
  me = s("div", {
    class: "text-sm font-medium"
  }, "\u56DE\u6EDA\u6267\u884C\u7ED3\u679C", -1);
  _e = {
    class: "flex items-center gap-2"
  };
  fe = {
    class: "text-xs text-gray-500"
  };
  ge = {
    class: "text-xs font-medium"
  };
  ye = {
    class: "text-xs text-gray-500 mt-0.5 break-all"
  };
  be = {
    key: 1
  };
  he = {
    class: "text-xs font-medium text-gray-500 mb-1.5"
  };
  we = J({
    __name: "BackupRollbackDrawer",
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
    setup(D, { emit: R }) {
      const d = D, V = R, z = K({
        get: () => d.visible,
        set: (e) => V("update:visible", e)
      }), B = m(false), h = m(""), w = m([]), f = m(false), g = m(""), y = m(""), i = m(null), C = {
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
          label: "\u56DE\u6EDA\u6210\u529F",
          type: "success"
        },
        Failed: {
          label: "\u56DE\u6EDA\u5931\u8D25",
          type: "danger"
        },
        RolledBack: {
          label: "\u5DF2\u56DE\u6EDA",
          type: "warning"
        }
      };
      function E(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function I(e) {
        return e == null || e < 0 ? "0 ms" : e < 1e3 ? `${e} ms` : `${(e / 1e3).toFixed(2)} s`;
      }
      function M(e, o) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (e == null ? void 0 : e.message) || o;
      }
      function N() {
        return __async(this, null, function* () {
          if (d.service) {
            B.value = true, h.value = "";
            try {
              const e = yield ee(d.service.id);
              w.value = e.data || [];
            } catch (e) {
              w.value = [], h.value = M(e, "\u83B7\u53D6\u5386\u53F2\u65E5\u671F\u5907\u4EFD\u5217\u8868\u5931\u8D25");
            } finally {
              B.value = false;
            }
          }
        });
      }
      function j(e) {
        return __async(this, null, function* () {
          if (!d.service || !e.hasValidArchive) return;
          const o = f.value ? "\u6CE8\u610F\uFF1A\u60A8\u5DF2\u52FE\u9009\u300C\u540C\u65F6\u8FD8\u539F\u4FDD\u7559\u914D\u7F6E\u6587\u4EF6\u300D\uFF0C\u5907\u4EFD\u4E2D\u7684\u914D\u7F6E\u5C06\u8986\u76D6\u5F53\u524D\u73B0\u7F51\u914D\u7F6E\uFF01" : "\u9ED8\u8BA4\u4E0D\u8986\u76D6\u73B0\u7F51\u4FDD\u7559\u767D\u540D\u5355\u914D\u7F6E\u6587\u4EF6\uFF08\u5982 appsettings.json / logs / data\uFF09\u3002";
          try {
            yield Y.confirm(`\u786E\u5B9A\u5C06\u670D\u52A1\u300C${d.service.serviceName}\u300D\u4E00\u952E\u56DE\u6EDA\u5230\u5386\u53F2\u5907\u4EFD\u300C${e.backupId}\u300D\uFF08\u539F\u7248\u672C\uFF1A${e.version || "\u672A\u8BB0\u5F55"}\uFF09\u5417\uFF1F${o}`, "\u786E\u8BA4\u4E00\u952E\u56DE\u6EDA", {
              confirmButtonText: "\u786E\u8BA4\u4E00\u952E\u56DE\u6EDA",
              cancelButtonText: "\u53D6\u6D88",
              type: f.value ? "error" : "warning"
            });
          } catch (e2) {
            return;
          }
          g.value = e.backupId, y.value = "", i.value = null;
          try {
            const u = yield te(d.service.id, {
              backupId: e.backupId,
              restorePreservedFiles: f.value
            });
            i.value = u.data, u.data.status === "Succeeded" ? A(`\u670D\u52A1\u300C${d.service.serviceName}\u300D\u5DF2\u6210\u529F\u56DE\u6EDA\u81F3 ${e.backupId}`, {
              type: "success"
            }) : A(u.data.errorMessage || "\u56DE\u6EDA\u6267\u884C\u5931\u8D25\uFF0C\u8BF7\u67E5\u770B\u6B65\u9AA4\u660E\u7EC6", {
              type: "error"
            }), V("completed", u.data);
          } catch (u) {
            y.value = M(u, "\u6267\u884C\u5386\u53F2\u5907\u4EFD\u56DE\u6EDA\u5931\u8D25");
          } finally {
            g.value = "";
          }
        });
      }
      return L(() => {
        var _a;
        return [
          d.visible,
          (_a = d.service) == null ? void 0 : _a.id
        ];
      }, ([e, o]) => {
        e && o && (f.value = false, y.value = "", i.value = null, N());
      }), (e, o) => {
        var _a, _b;
        const u = c("el-checkbox"), S = c("el-button"), $ = c("el-alert"), p = c("el-table-column"), x = c("el-tag"), F = c("el-table"), T = c("el-timeline-item"), U = c("el-timeline"), H = c("el-drawer"), q = Q("loading");
        return n(), _(H, {
          modelValue: z.value,
          "onUpdate:modelValue": o[3] || (o[3] = (t) => z.value = t),
          title: `\u5386\u53F2\u5907\u4EFD\u56DE\u6EDA \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "780px",
          "destroy-on-close": ""
        }, {
          default: a(() => {
            var _a2, _b2;
            return [
              e.service ? (n(), k("div", ae, [
                s("div", le, [
                  s("div", se, [
                    s("div", ie, [
                      v(" \u5907\u4EFD\u5B58\u50A8\u76EE\u5F55\uFF1A"),
                      s("code", oe, "backups/" + r(e.service.serviceName) + "/<yyyy-MM-dd_HHmmss>/", 1)
                    ]),
                    l(u, {
                      modelValue: f.value,
                      "onUpdate:modelValue": o[0] || (o[0] = (t) => f.value = t),
                      disabled: !!g.value
                    }, {
                      default: a(() => [
                        re
                      ]),
                      _: 1
                    }, 8, [
                      "modelValue",
                      "disabled"
                    ])
                  ]),
                  l(S, {
                    size: "small",
                    icon: G(Z)("ep:refresh"),
                    loading: B.value,
                    onClick: N
                  }, {
                    default: a(() => [
                      v(" \u5237\u65B0\u5907\u4EFD\u5217\u8868 ")
                    ]),
                    _: 1
                  }, 8, [
                    "icon",
                    "loading"
                  ])
                ]),
                h.value ? (n(), _($, {
                  key: 0,
                  type: "error",
                  "show-icon": "",
                  title: h.value,
                  onClose: o[1] || (o[1] = (t) => h.value = "")
                }, null, 8, [
                  "title"
                ])) : b("", true),
                y.value ? (n(), _($, {
                  key: 1,
                  type: "error",
                  "show-icon": "",
                  title: y.value,
                  onClose: o[2] || (o[2] = (t) => y.value = "")
                }, null, 8, [
                  "title"
                ])) : b("", true),
                O((n(), _(F, {
                  data: w.value,
                  border: "",
                  size: "small",
                  "empty-text": "\u6682\u65E0\u5386\u53F2\u65E5\u671F\u5907\u4EFD\uFF0C\u9996\u6B21\u6267\u884C\u5347\u7EA7\u65F6\u5C06\u81EA\u52A8\u751F\u6210"
                }, {
                  default: a(() => [
                    l(p, {
                      label: "\u5907\u4EFD\u6807\u8BC6 (\u65E5\u671F\u65F6\u95F4)",
                      prop: "backupId",
                      "min-width": "180"
                    }, {
                      default: a(({ row: t }) => [
                        s("div", ne, r(t.backupId), 1),
                        s("div", {
                          class: "text-[11px] text-gray-400 truncate",
                          title: t.relativePath
                        }, r(t.relativePath), 9, de)
                      ]),
                      _: 1
                    }),
                    l(p, {
                      label: "\u5907\u4EFD\u65F6\u95F4",
                      prop: "createdAt",
                      width: "165"
                    }),
                    l(p, {
                      label: "\u539F\u7248\u672C",
                      prop: "version",
                      width: "100"
                    }, {
                      default: a(({ row: t }) => [
                        t.version ? (n(), _(x, {
                          key: 0,
                          size: "small",
                          effect: "plain"
                        }, {
                          default: a(() => [
                            v(r(t.version), 1)
                          ]),
                          _: 2
                        }, 1024)) : (n(), k("span", ce, "-"))
                      ]),
                      _: 1
                    }),
                    l(p, {
                      label: "\u5927\u5C0F / \u6587\u4EF6\u6570",
                      width: "125"
                    }, {
                      default: a(({ row: t }) => [
                        s("div", null, r(E(t.archiveSizeBytes)), 1),
                        s("div", ue, r(t.fileCount) + " \u4E2A\u6587\u4EF6", 1)
                      ]),
                      _: 1
                    }),
                    l(p, {
                      label: "\u5F52\u6863\u72B6\u6001",
                      width: "90"
                    }, {
                      default: a(({ row: t }) => [
                        l(x, {
                          type: t.hasValidArchive ? "success" : "danger",
                          size: "small"
                        }, {
                          default: a(() => [
                            v(r(t.hasValidArchive ? "\u53EF\u7528" : "\u7F3A\u5931"), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type"
                        ])
                      ]),
                      _: 1
                    }),
                    l(p, {
                      label: "\u64CD\u4F5C",
                      width: "105",
                      fixed: "right"
                    }, {
                      default: a(({ row: t }) => [
                        l(S, {
                          type: "warning",
                          size: "small",
                          link: "",
                          disabled: !t.hasValidArchive || !!g.value && g.value !== t.backupId,
                          loading: g.value === t.backupId,
                          onClick: (P) => j(t)
                        }, {
                          default: a(() => [
                            v(" \u4E00\u952E\u56DE\u6EDA ")
                          ]),
                          _: 2
                        }, 1032, [
                          "disabled",
                          "loading",
                          "onClick"
                        ])
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }, 8, [
                  "data"
                ])), [
                  [
                    q,
                    B.value
                  ]
                ]),
                i.value ? (n(), k("div", pe, [
                  s("div", ve, [
                    me,
                    s("div", _e, [
                      l(x, {
                        type: (_b2 = (_a2 = C[i.value.status]) == null ? void 0 : _a2.type) != null ? _b2 : "info",
                        size: "small"
                      }, {
                        default: a(() => {
                          var _a3, _b3;
                          return [
                            v(r((_b3 = (_a3 = C[i.value.status]) == null ? void 0 : _a3.label) != null ? _b3 : i.value.status), 1)
                          ];
                        }),
                        _: 1
                      }, 8, [
                        "type"
                      ]),
                      s("span", fe, " \u8017\u65F6 " + r(I(i.value.durationMs)), 1)
                    ])
                  ]),
                  i.value.errorMessage ? (n(), _($, {
                    key: 0,
                    type: "error",
                    "show-icon": "",
                    closable: false,
                    title: i.value.errorMessage
                  }, null, 8, [
                    "title"
                  ])) : b("", true),
                  l(U, null, {
                    default: a(() => [
                      (n(true), k(W, null, X(i.value.steps, (t, P) => (n(), _(T, {
                        key: P,
                        type: t.isSuccess ? "success" : "danger",
                        timestamp: `${t.startedAt} \xB7 ${I(t.durationMs)}`
                      }, {
                        default: a(() => [
                          s("div", ge, [
                            s("span", null, r(t.stepName), 1),
                            l(x, {
                              size: "small",
                              effect: "plain",
                              class: "ml-1.5"
                            }, {
                              default: a(() => [
                                v(r(t.stage), 1)
                              ]),
                              _: 2
                            }, 1024)
                          ]),
                          s("div", ye, r(t.message), 1)
                        ]),
                        _: 2
                      }, 1032, [
                        "type",
                        "timestamp"
                      ]))), 128))
                    ]),
                    _: 1
                  }),
                  i.value.skippedFiles.length > 0 ? (n(), k("div", be, [
                    s("div", he, " \u4FDD\u7559\u6587\u4EF6\u4FDD\u62A4\u660E\u7EC6\uFF08\u5171 " + r(i.value.skippedFiles.length) + " \u9879\uFF09 ", 1),
                    l(F, {
                      data: i.value.skippedFiles,
                      size: "small",
                      border: ""
                    }, {
                      default: a(() => [
                        l(p, {
                          label: "\u6587\u4EF6\u8DEF\u5F84",
                          prop: "relativePath",
                          "min-width": "200"
                        }),
                        l(p, {
                          label: "\u5904\u7406\u65B9\u5F0F",
                          prop: "action",
                          width: "160"
                        }, {
                          default: a(({ row: t }) => [
                            l(x, {
                              size: "small",
                              type: "info"
                            }, {
                              default: a(() => [
                                v(r(t.action === "PreservedSkipped" ? "\u5DF2\u8DF3\u8FC7\u4FDD\u62A4\u73B0\u7F51" : t.action), 1)
                              ]),
                              _: 2
                            }, 1024)
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "data"
                    ])
                  ])) : b("", true)
                ])) : b("", true)
              ])) : b("", true)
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
  we as _,
  __tla
};
