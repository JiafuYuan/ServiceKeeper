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
import { d as de, v as V, q as v, J as ve, r as B, j as fe, o as s, h as n, i as o, f as r, b as S, e as Q, g as c, c as y, Q as N, R as E, U as k, V as f, w as T, S as M, a5 as pe, aT as ye, aP as W, aA as j, __tla as __tla_0 } from "./index-CgKz9MIP.js";
import { u as G, __tla as __tla_1 } from "./hooks-DiD-x0J6.js";
import { g as ge, a as X, v as me, s as xe, __tla as __tla_2 } from "./config-Bp_cUc18.js";
import { r as he, __tla as __tla_3 } from "./service-BvDYF1k6.js";
let Xe;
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
  let ke, _e, be, we, Ce, Be, Pe, $e, Se, Ne, ze, Fe, Re, Oe, Je, De, Ve, Ee, Te, Me, je, Le, Ke, Ue, Ae, Ie, qe;
  ke = {
    class: "flex h-full gap-4 overflow-hidden"
  };
  _e = {
    class: "w-[340px] shrink-0 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
  };
  be = {
    class: "px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex items-center justify-between gap-2"
  };
  we = [
    "title"
  ];
  Ce = {
    class: "px-3 py-1.5 bg-white dark:bg-gray-900 border-b border-gray-200 dark:border-gray-700 flex flex-wrap items-center gap-1 text-xs"
  };
  Be = r("span", {
    class: "text-gray-400"
  }, "/", -1);
  Pe = {
    class: "flex-1 overflow-auto p-1.5"
  };
  $e = {
    key: 1,
    class: "py-12 text-center text-xs text-gray-400"
  };
  Se = {
    key: 2,
    class: "flex flex-col gap-0.5"
  };
  Ne = [
    "onClick"
  ];
  ze = {
    class: "flex items-center gap-1.5 min-w-0 flex-1"
  };
  Fe = [
    "title"
  ];
  Re = {
    class: "flex items-center gap-1 shrink-0"
  };
  Oe = {
    key: 3,
    class: "text-[11px] text-gray-400 w-[52px] text-right"
  };
  Je = {
    class: "flex-1 min-w-0 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
  };
  De = {
    key: 0,
    class: "flex-1 flex flex-col items-center justify-center text-gray-400 gap-2 p-6"
  };
  Ve = r("div", {
    class: "text-sm text-gray-500"
  }, "\u8BF7\u4ECE\u5DE6\u4FA7\u9009\u62E9\u8981\u67E5\u770B\u6216\u7F16\u8F91\u7684\u914D\u7F6E\u6587\u4EF6", -1);
  Ee = r("div", {
    class: "text-xs text-gray-400"
  }, " \u652F\u6301 .json \u5F3A\u5236\u8BED\u6CD5\u6821\u9A8C\u3001\u4FDD\u5B58\u524D\u81EA\u52A8\u751F\u6210\u65F6\u95F4\u6233 .bak \u5907\u4EFD\u4E0E\u539F\u5B50\u5B89\u5168\u843D\u76D8\uFF1B.bak \u6587\u4EF6\u4EC5\u53EA\u8BFB\u9884\u89C8 ", -1);
  Te = [
    Ve,
    Ee
  ];
  Me = {
    class: "px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex flex-wrap items-center justify-between gap-2"
  };
  je = {
    class: "flex flex-wrap items-center gap-2 min-w-0"
  };
  Le = {
    class: "font-mono text-xs font-semibold truncate"
  };
  Ke = {
    class: "text-xs text-gray-400"
  };
  Ue = {
    class: "flex flex-wrap items-center gap-2"
  };
  Ae = [
    "readonly"
  ];
  Ie = {
    class: "px-3 py-1.5 bg-gray-50 dark:bg-gray-800 border-t border-gray-200 dark:border-gray-700 flex items-center justify-between text-[11px] text-gray-500"
  };
  qe = {
    class: "font-mono"
  };
  Xe = de({
    __name: "ConfigDrawer",
    props: {
      visible: {
        type: Boolean
      },
      service: {}
    },
    emits: [
      "update:visible",
      "restarted"
    ],
    setup(Y, { emit: Z }) {
      const u = Y, L = Z, K = V({
        get: () => u.visible,
        set: (e) => L("update:visible", e)
      }), z = v(false), O = v(false), F = v(false), J = v(false), _ = v(""), m = v(null), P = v(""), t = v(null), d = v(""), $ = v(""), b = v(""), w = v(""), p = v(""), g = v(""), U = V(() => t.value !== null && !t.value.isReadOnly && d.value !== $.value), ee = V(() => {
        if (!_.value) return [];
        const e = _.value.split("/").filter(Boolean);
        return e.map((a, i) => ({
          name: a,
          path: e.slice(0, i + 1).join("/")
        }));
      });
      function A(e) {
        return !!(e && e.toLowerCase().endsWith(".new"));
      }
      function I(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function D(e, a) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (e == null ? void 0 : e.message) || a;
      }
      function C(e = "") {
        return __async(this, null, function* () {
          if (u.service) {
            z.value = true, P.value = "";
            try {
              const a = yield ge(u.service.id, e);
              m.value = a.data, _.value = a.data.currentSubPath;
            } catch (a) {
              m.value = null, P.value = D(a, "\u52A0\u8F7D\u5DE5\u4F5C\u76EE\u5F55\u5931\u8D25");
            } finally {
              z.value = false;
            }
          }
        });
      }
      function R(e, a = false) {
        return __async(this, null, function* () {
          var _a;
          if (u.service) {
            if (U.value) try {
              yield W.confirm("\u5F53\u524D\u6587\u4EF6\u5B58\u5728\u672A\u4FDD\u5B58\u4FEE\u6539\uFF0C\u5207\u6362\u6587\u4EF6\u5C06\u4E22\u5F03\u672A\u4FDD\u5B58\u5185\u5BB9\uFF0C\u662F\u5426\u7EE7\u7EED\uFF1F", "\u672A\u4FDD\u5B58\u63D0\u9192", {
                confirmButtonText: "\u653E\u5F03\u4FEE\u6539\u5E76\u5207\u6362",
                cancelButtonText: "\u53D6\u6D88",
                type: "warning"
              });
            } catch (e2) {
              b.value = ((_a = t.value) == null ? void 0 : _a.isBackupFile) ? t.value.relativePath : "";
              return;
            }
            O.value = true, p.value = "", g.value = "";
            try {
              const i = yield X(u.service.id, e);
              t.value = i.data, d.value = i.data.content, $.value = i.data.content, i.data.isBackupFile ? a || (b.value = i.data.relativePath) : (w.value = i.data.relativePath, b.value = "");
            } catch (e2) {
            } finally {
              O.value = false;
            }
          }
        });
      }
      function ae(e) {
        if (e.isDirectory) {
          C(e.relativePath);
          return;
        }
        if (!e.isEditable && !e.isBackupFile) {
          j("\u8BE5\u6587\u4EF6\u4E3A\u4E8C\u8FDB\u5236\u6587\u4EF6\u6216\u8D85\u8FC7 2 MB \u4E0A\u9650\uFF0C\u4E0D\u652F\u6301\u5728\u7EBF\u67E5\u770B\u7F16\u8F91\u3002", {
            type: "warning"
          });
          return;
        }
        R(e.relativePath);
      }
      function te(e) {
        if (!e) {
          w.value && R(w.value, true);
          return;
        }
        R(e, true);
      }
      function le() {
        return __async(this, null, function* () {
          var _a;
          if (!(!u.service || !t.value)) {
            J.value = true, p.value = "", g.value = "";
            try {
              const e = yield me(u.service.id, d.value);
              if (e.data.isValid) g.value = "JSON \u8BED\u6CD5\u6821\u9A8C\u901A\u8FC7\u3002";
              else {
                const a = e.data.lineNumber ? `\u7B2C ${e.data.lineNumber} \u884C\uFF0C\u7B2C ${(_a = e.data.bytePositionInLine) != null ? _a : 0} \u5B57\u8282` : "\u8BED\u6CD5\u9519\u8BEF";
                p.value = `JSON \u6821\u9A8C\u5931\u8D25\uFF08${a}\uFF09\uFF1A${e.data.errorMessage || "\u683C\u5F0F\u4E0D\u5408\u6CD5"}`;
              }
            } catch (e) {
              p.value = D(e, "JSON \u6821\u9A8C\u8BF7\u6C42\u5931\u8D25");
            } finally {
              J.value = false;
            }
          }
        });
      }
      function se() {
        p.value = "", g.value = "";
        try {
          const e = JSON.parse(d.value);
          d.value = JSON.stringify(e, null, 2), g.value = "\u5DF2\u683C\u5F0F\u5316 JSON\u3002";
        } catch (e) {
          p.value = `\u65E0\u6CD5\u683C\u5F0F\u5316\uFF08\u8BF7\u5148\u4FEE\u590D JSON \u8BED\u6CD5\u9519\u8BEF\uFF0C\u542B\u6CE8\u91CA\u7684 JSON \u8BF7\u624B\u52A8\u8C03\u6574\uFF09\uFF1A${(e == null ? void 0 : e.message) || ""}`;
        }
      }
      function q() {
        return __async(this, null, function* () {
          if (!(!u.service || !t.value || t.value.isReadOnly)) {
            F.value = true, p.value = "", g.value = "";
            try {
              const a = (yield xe(u.service.id, {
                relativePath: t.value.relativePath,
                content: d.value
              })).data;
              if ($.value = d.value, g.value = a.backupRelativePath ? `\u914D\u7F6E\u5DF2\u4FDD\u5B58\u5E76\u751F\u6210\u5907\u4EFD\uFF1A${a.backupRelativePath}` : "\u914D\u7F6E\u5DF2\u4FDD\u5B58\u3002", yield Promise.all([
                C(_.value),
                ie(t.value.relativePath)
              ]), a.serviceIsRunning && a.suggestRestart) {
                const i = a.backupRelativePath ? `\u5E76\u751F\u6210\u5907\u4EFD ${a.backupRelativePath}` : "";
                try {
                  yield W.confirm(`\u914D\u7F6E\u5DF2\u4FDD\u5B58${i}\uFF0C\u662F\u5426\u7ACB\u5373\u91CD\u542F\u670D\u52A1\u300C${u.service.serviceName}\u300D\u4F7F\u5176\u751F\u6548\uFF1F`, "\u914D\u7F6E\u5DF2\u4FDD\u5B58", {
                    confirmButtonText: "\u7ACB\u5373\u91CD\u542F",
                    cancelButtonText: "\u7A0D\u540E\u624B\u52A8\u91CD\u542F",
                    type: "success"
                  });
                  try {
                    const x = yield he(u.service.id);
                    j(x.data.message || "\u670D\u52A1\u91CD\u542F\u5B8C\u6210", {
                      type: x.data.isSuccess ? "success" : "error"
                    }), L("restarted", u.service.id);
                  } catch (e) {
                  }
                } catch (e) {
                }
              } else {
                const i = a.backupRelativePath ? `\uFF0C\u5DF2\u81EA\u52A8\u5907\u4EFD\u81F3 ${a.backupRelativePath}` : "";
                j(`\u914D\u7F6E\u5DF2\u4FDD\u5B58${i}`, {
                  type: "success"
                });
              }
            } catch (e) {
              p.value = D(e, "\u4FDD\u5B58\u914D\u7F6E\u6587\u4EF6\u5931\u8D25");
            } finally {
              F.value = false;
            }
          }
        });
      }
      function ie(e) {
        return __async(this, null, function* () {
          if (u.service) try {
            const a = yield X(u.service.id, e);
            t.value = a.data, $.value = a.data.content, d.value = a.data.content;
          } catch (e2) {
          }
        });
      }
      function re(e) {
        var _a;
        if (e.key === "Tab" && !((_a = t.value) == null ? void 0 : _a.isReadOnly)) {
          e.preventDefault();
          const a = e.target, i = a.selectionStart, x = a.selectionEnd;
          d.value = d.value.substring(0, i) + "  " + d.value.substring(x), requestAnimationFrame(() => {
            a.selectionStart = a.selectionEnd = i + 2;
          });
        } else (e.ctrlKey || e.metaKey) && e.key.toLowerCase() === "s" && (e.preventDefault(), !F.value && t.value && !t.value.isReadOnly && q());
      }
      return ve(() => {
        var _a;
        return [
          u.visible,
          (_a = u.service) == null ? void 0 : _a.id
        ];
      }, ([e, a]) => {
        e && a && (_.value = "", m.value = null, P.value = "", t.value = null, d.value = "", $.value = "", b.value = "", w.value = "", p.value = "", g.value = "", C(""));
      }), (e, a) => {
        var _a, _b;
        const i = B("el-button"), x = B("el-alert"), h = B("el-tag"), ne = B("el-option"), oe = B("el-select"), ue = B("el-drawer"), H = fe("loading");
        return s(), n(ue, {
          modelValue: K.value,
          "onUpdate:modelValue": a[7] || (a[7] = (l) => K.value = l),
          title: `\u914D\u7F6E\u7BA1\u7406 \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "84%",
          "destroy-on-close": ""
        }, {
          default: o(() => {
            var _a2, _b2, _c;
            return [
              r("div", ke, [
                r("div", _e, [
                  r("div", be, [
                    r("div", {
                      class: "text-xs font-medium truncate",
                      title: (_a2 = m.value) == null ? void 0 : _a2.workDirectory
                    }, " \u5DE5\u4F5C\u76EE\u5F55\u6587\u4EF6\u6811 ", 8, we),
                    S(i, {
                      size: "small",
                      link: "",
                      type: "primary",
                      icon: Q(G)("ep:refresh"),
                      loading: z.value,
                      onClick: a[0] || (a[0] = (l) => C(_.value))
                    }, {
                      default: o(() => [
                        c(" \u5237\u65B0 ")
                      ]),
                      _: 1
                    }, 8, [
                      "icon",
                      "loading"
                    ])
                  ]),
                  r("div", Ce, [
                    S(i, {
                      link: "",
                      type: "primary",
                      size: "small",
                      onClick: a[1] || (a[1] = (l) => C(""))
                    }, {
                      default: o(() => [
                        c(" \u6839\u76EE\u5F55 ")
                      ]),
                      _: 1
                    }),
                    (s(true), y(N, null, E(ee.value, (l) => (s(), y(N, {
                      key: l.path
                    }, [
                      Be,
                      S(i, {
                        link: "",
                        type: "primary",
                        size: "small",
                        onClick: (ce) => C(l.path)
                      }, {
                        default: o(() => [
                          c(k(l.name), 1)
                        ]),
                        _: 2
                      }, 1032, [
                        "onClick"
                      ])
                    ], 64))), 128))
                  ]),
                  ((_b2 = m.value) == null ? void 0 : _b2.isTruncated) ? (s(), n(x, {
                    key: 0,
                    type: "warning",
                    "show-icon": "",
                    closable: false,
                    title: `\u5F53\u524D\u76EE\u5F55\u8D85\u8FC7 ${m.value.maxEntries} \u9879\uFF0C\u4EC5\u663E\u793A\u524D ${m.value.maxEntries} \u9879`
                  }, null, 8, [
                    "title"
                  ])) : f("", true),
                  T((s(), y("div", Pe, [
                    P.value ? (s(), n(x, {
                      key: 0,
                      type: "error",
                      "show-icon": "",
                      closable: false,
                      title: P.value
                    }, null, 8, [
                      "title"
                    ])) : m.value && m.value.items.length === 0 ? (s(), y("div", $e, " \u5F53\u524D\u76EE\u5F55\u4E3A\u7A7A ")) : (s(), y("div", Se, [
                      (s(true), y(N, null, E(((_c = m.value) == null ? void 0 : _c.items) || [], (l) => {
                        var _a3;
                        return s(), y("div", {
                          key: l.relativePath,
                          class: M([
                            "flex items-center justify-between gap-2 px-2 py-1.5 rounded cursor-pointer text-xs transition-colors",
                            [
                              ((_a3 = t.value) == null ? void 0 : _a3.relativePath) === l.relativePath ? "bg-blue-50 dark:bg-blue-900/40 text-blue-600 font-medium" : "hover:bg-gray-100 dark:hover:bg-gray-800"
                            ]
                          ]),
                          onClick: (ce) => ae(l)
                        }, [
                          r("div", ze, [
                            (s(), n(pe(Q(G)(l.isDirectory ? "ri:folder-3-line" : l.isBackupFile ? "ri:history-line" : "ri:file-code-line")), {
                              class: M([
                                "shrink-0 text-sm",
                                l.isDirectory ? "text-amber-500" : l.isBackupFile ? "text-orange-400" : "text-blue-500"
                              ])
                            }, null, 8, [
                              "class"
                            ])),
                            r("span", {
                              class: "truncate",
                              title: l.name
                            }, k(l.name), 9, Fe)
                          ]),
                          r("div", Re, [
                            l.isPreserved ? (s(), n(h, {
                              key: 0,
                              size: "small",
                              type: "success",
                              effect: "light"
                            }, {
                              default: o(() => [
                                c(" \u5347\u7EA7\u4FDD\u7559 ")
                              ]),
                              _: 1
                            })) : f("", true),
                            !l.isDirectory && A(l.name) ? (s(), n(h, {
                              key: 1,
                              size: "small",
                              type: "primary",
                              effect: "plain"
                            }, {
                              default: o(() => [
                                c(" \u65B0\u7248\u672C\u53C2\u8003 ")
                              ]),
                              _: 1
                            })) : f("", true),
                            l.isBackupFile ? (s(), n(h, {
                              key: 2,
                              size: "small",
                              type: "warning",
                              effect: "plain"
                            }, {
                              default: o(() => [
                                c(" .bak ")
                              ]),
                              _: 1
                            })) : f("", true),
                            l.isDirectory ? f("", true) : (s(), y("span", Oe, k(I(l.sizeBytes)), 1))
                          ])
                        ], 10, Ne);
                      }), 128))
                    ]))
                  ])), [
                    [
                      H,
                      z.value
                    ]
                  ])
                ]),
                T((s(), y("div", Je, [
                  t.value ? (s(), y(N, {
                    key: 1
                  }, [
                    r("div", Me, [
                      r("div", je, [
                        r("span", Le, k(t.value.relativePath), 1),
                        t.value.isPreserved ? (s(), n(h, {
                          key: 0,
                          size: "small",
                          type: "success"
                        }, {
                          default: o(() => [
                            c(" \u5347\u7EA7\u4FDD\u7559 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        A(t.value.fileName) ? (s(), n(h, {
                          key: 1,
                          size: "small",
                          type: "primary",
                          effect: "plain"
                        }, {
                          default: o(() => [
                            c(" \u65B0\u7248\u672C\u53C2\u8003 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        t.value.isBackupFile ? (s(), n(h, {
                          key: 2,
                          size: "small",
                          type: "warning"
                        }, {
                          default: o(() => [
                            c(" \u5907\u4EFD\u53EA\u8BFB\u9884\u89C8 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        U.value ? (s(), n(h, {
                          key: 3,
                          size: "small",
                          type: "danger",
                          effect: "plain"
                        }, {
                          default: o(() => [
                            c(" \u672A\u4FDD\u5B58 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        S(h, {
                          size: "small",
                          type: "info",
                          effect: "plain"
                        }, {
                          default: o(() => [
                            c(k(t.value.encoding), 1)
                          ]),
                          _: 1
                        }),
                        r("span", Ke, " \u4FEE\u6539\u4E8E " + k(t.value.lastModifiedTime), 1)
                      ]),
                      r("div", Ue, [
                        t.value.backups.length > 0 ? (s(), n(oe, {
                          key: 0,
                          modelValue: b.value,
                          "onUpdate:modelValue": a[2] || (a[2] = (l) => b.value = l),
                          size: "small",
                          clearable: "",
                          placeholder: "\u5386\u53F2 .bak \u5907\u4EFD\u9884\u89C8",
                          class: "!w-[230px]",
                          onChange: te
                        }, {
                          default: o(() => [
                            (s(true), y(N, null, E(t.value.backups, (l) => (s(), n(ne, {
                              key: l.relativePath,
                              label: l.fileName,
                              value: l.relativePath
                            }, null, 8, [
                              "label",
                              "value"
                            ]))), 128))
                          ]),
                          _: 1
                        }, 8, [
                          "modelValue"
                        ])) : f("", true),
                        t.value.isBackupFile && w.value ? (s(), n(i, {
                          key: 1,
                          size: "small",
                          onClick: a[3] || (a[3] = (l) => R(w.value, true))
                        }, {
                          default: o(() => [
                            c(" \u8FD4\u56DE\u4E3B\u6587\u4EF6 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        t.value.isJson && !t.value.isReadOnly ? (s(), n(i, {
                          key: 2,
                          size: "small",
                          onClick: se
                        }, {
                          default: o(() => [
                            c(" \u683C\u5F0F\u5316 JSON ")
                          ]),
                          _: 1
                        })) : f("", true),
                        t.value.isJson ? (s(), n(i, {
                          key: 3,
                          size: "small",
                          loading: J.value,
                          onClick: le
                        }, {
                          default: o(() => [
                            c(" \u6821\u9A8C JSON ")
                          ]),
                          _: 1
                        }, 8, [
                          "loading"
                        ])) : f("", true),
                        S(i, {
                          type: "primary",
                          size: "small",
                          loading: F.value,
                          disabled: t.value.isReadOnly,
                          onClick: q
                        }, {
                          default: o(() => [
                            c(" \u4FDD\u5B58\u914D\u7F6E ")
                          ]),
                          _: 1
                        }, 8, [
                          "loading",
                          "disabled"
                        ])
                      ])
                    ]),
                    p.value ? (s(), n(x, {
                      key: 0,
                      type: "error",
                      "show-icon": "",
                      title: p.value,
                      onClose: a[4] || (a[4] = (l) => p.value = "")
                    }, null, 8, [
                      "title"
                    ])) : g.value ? (s(), n(x, {
                      key: 1,
                      type: "success",
                      "show-icon": "",
                      title: g.value,
                      onClose: a[5] || (a[5] = (l) => g.value = "")
                    }, null, 8, [
                      "title"
                    ])) : f("", true),
                    T(r("textarea", {
                      "onUpdate:modelValue": a[6] || (a[6] = (l) => d.value = l),
                      readonly: t.value.isReadOnly,
                      spellcheck: "false",
                      class: M([
                        "flex-1 w-full resize-none border-0 outline-none p-3 font-mono text-xs leading-5 bg-[#1e1e1e] text-[#d4d4d4]",
                        {
                          "opacity-85 cursor-default": t.value.isReadOnly
                        }
                      ]),
                      onKeydown: re
                    }, null, 42, Ae), [
                      [
                        ye,
                        d.value
                      ]
                    ]),
                    r("div", Ie, [
                      r("span", null, [
                        c("SHA256: "),
                        r("code", qe, k(t.value.sha256.slice(0, 16)) + "...", 1)
                      ]),
                      r("span", null, "\u5927\u5C0F\uFF1A" + k(I(t.value.sizeBytes)) + " \xB7 Ctrl+S \u5FEB\u901F\u4FDD\u5B58", 1)
                    ])
                  ], 64)) : (s(), y("div", De, Te))
                ])), [
                  [
                    H,
                    O.value
                  ]
                ])
              ])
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
  Xe as _,
  __tla
};
