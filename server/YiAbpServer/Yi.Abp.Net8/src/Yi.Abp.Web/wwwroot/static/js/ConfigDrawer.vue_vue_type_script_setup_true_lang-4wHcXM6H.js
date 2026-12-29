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
import { aS as D, d as ve, v as j, q as v, J as fe, r as P, j as pe, o as s, h as n, i as o, f as i, b as z, e as X, g as c, c as y, Q as F, R as M, U as b, V as f, w as q, S as L, a5 as ye, aT as ge, aP as Y, aA as K, __tla as __tla_0 } from "./index-ouWdieYA.js";
import { u as Z, __tla as __tla_1 } from "./hooks-DkTJQOZE.js";
import { r as me, __tla as __tla_2 } from "./service-ChNj8MF7.js";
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
  })()
]).then(() => __async(void 0, null, function* () {
  let xe, ee, he, ke, _e, be, we, Ce, $e, Be, Pe, Se, Ne, ze, Fe, Re, Oe, Je, De, Ve, Ee, Te, je, Me, qe, Le, Ke, Ue, Ae, Ie, He;
  xe = (h, m = "") => D.request("get", `/service-config/${h}/entries`, {
    params: m ? {
      subPath: m
    } : void 0
  });
  ee = (h, m) => D.request("get", `/service-config/${h}/file`, {
    params: {
      relativePath: m
    }
  });
  he = (h, m) => D.request("put", `/service-config/${h}/file`, {
    data: m
  });
  ke = (h, m) => D.request("post", `/service-config/${h}/validate-json`, {
    data: {
      content: m
    }
  });
  _e = {
    class: "flex h-full gap-4 overflow-hidden"
  };
  be = {
    class: "w-[340px] shrink-0 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
  };
  we = {
    class: "px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex items-center justify-between gap-2"
  };
  Ce = [
    "title"
  ];
  $e = {
    class: "px-3 py-1.5 bg-white dark:bg-gray-900 border-b border-gray-200 dark:border-gray-700 flex flex-wrap items-center gap-1 text-xs"
  };
  Be = i("span", {
    class: "text-gray-400"
  }, "/", -1);
  Pe = {
    class: "flex-1 overflow-auto p-1.5"
  };
  Se = {
    key: 1,
    class: "py-12 text-center text-xs text-gray-400"
  };
  Ne = {
    key: 2,
    class: "flex flex-col gap-0.5"
  };
  ze = [
    "onClick"
  ];
  Fe = {
    class: "flex items-center gap-1.5 min-w-0 flex-1"
  };
  Re = [
    "title"
  ];
  Oe = {
    class: "flex items-center gap-1 shrink-0"
  };
  Je = {
    key: 3,
    class: "text-[11px] text-gray-400 w-[52px] text-right"
  };
  De = {
    class: "flex-1 min-w-0 flex flex-col border border-gray-200 dark:border-gray-700 rounded overflow-hidden"
  };
  Ve = {
    key: 0,
    class: "flex-1 flex flex-col items-center justify-center text-gray-400 gap-2 p-6"
  };
  Ee = i("div", {
    class: "text-sm text-gray-500"
  }, "\u8BF7\u4ECE\u5DE6\u4FA7\u9009\u62E9\u8981\u67E5\u770B\u6216\u7F16\u8F91\u7684\u914D\u7F6E\u6587\u4EF6", -1);
  Te = i("div", {
    class: "text-xs text-gray-400"
  }, " \u652F\u6301 .json \u5F3A\u5236\u8BED\u6CD5\u6821\u9A8C\u3001\u4FDD\u5B58\u524D\u81EA\u52A8\u751F\u6210\u65F6\u95F4\u6233 .bak \u5907\u4EFD\u4E0E\u539F\u5B50\u5B89\u5168\u843D\u76D8\uFF1B.bak \u6587\u4EF6\u4EC5\u53EA\u8BFB\u9884\u89C8 ", -1);
  je = [
    Ee,
    Te
  ];
  Me = {
    class: "px-3 py-2 bg-gray-50 dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 flex flex-wrap items-center justify-between gap-2"
  };
  qe = {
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
  He = {
    class: "font-mono"
  };
  Xe = ve({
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
    setup(h, { emit: m }) {
      const u = h, U = m, A = j({
        get: () => u.visible,
        set: (e) => U("update:visible", e)
      }), R = v(false), V = v(false), O = v(false), E = v(false), w = v(""), x = v(null), S = v(""), t = v(null), d = v(""), N = v(""), C = v(""), $ = v(""), p = v(""), g = v(""), I = j(() => t.value !== null && !t.value.isReadOnly && d.value !== N.value), ae = j(() => {
        if (!w.value) return [];
        const e = w.value.split("/").filter(Boolean);
        return e.map((a, r) => ({
          name: a,
          path: e.slice(0, r + 1).join("/")
        }));
      });
      function H(e) {
        return !!(e && e.toLowerCase().endsWith(".new"));
      }
      function Q(e) {
        return !e || e <= 0 ? "0 B" : e < 1024 ? `${e} B` : e < 1024 * 1024 ? `${(e / 1024).toFixed(1)} KB` : `${(e / (1024 * 1024)).toFixed(2)} MB`;
      }
      function T(e, a) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = e == null ? void 0 : e.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = e == null ? void 0 : e.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (e == null ? void 0 : e.message) || a;
      }
      function B(e = "") {
        return __async(this, null, function* () {
          if (u.service) {
            R.value = true, S.value = "";
            try {
              const a = yield xe(u.service.id, e);
              x.value = a.data, w.value = a.data.currentSubPath;
            } catch (a) {
              x.value = null, S.value = T(a, "\u52A0\u8F7D\u5DE5\u4F5C\u76EE\u5F55\u5931\u8D25");
            } finally {
              R.value = false;
            }
          }
        });
      }
      function J(e, a = false) {
        return __async(this, null, function* () {
          var _a;
          if (u.service) {
            if (I.value) try {
              yield Y.confirm("\u5F53\u524D\u6587\u4EF6\u5B58\u5728\u672A\u4FDD\u5B58\u4FEE\u6539\uFF0C\u5207\u6362\u6587\u4EF6\u5C06\u4E22\u5F03\u672A\u4FDD\u5B58\u5185\u5BB9\uFF0C\u662F\u5426\u7EE7\u7EED\uFF1F", "\u672A\u4FDD\u5B58\u63D0\u9192", {
                confirmButtonText: "\u653E\u5F03\u4FEE\u6539\u5E76\u5207\u6362",
                cancelButtonText: "\u53D6\u6D88",
                type: "warning"
              });
            } catch (e2) {
              C.value = ((_a = t.value) == null ? void 0 : _a.isBackupFile) ? t.value.relativePath : "";
              return;
            }
            V.value = true, p.value = "", g.value = "";
            try {
              const r = yield ee(u.service.id, e);
              t.value = r.data, d.value = r.data.content, N.value = r.data.content, r.data.isBackupFile ? a || (C.value = r.data.relativePath) : ($.value = r.data.relativePath, C.value = "");
            } catch (e2) {
            } finally {
              V.value = false;
            }
          }
        });
      }
      function te(e) {
        if (e.isDirectory) {
          B(e.relativePath);
          return;
        }
        if (!e.isEditable && !e.isBackupFile) {
          K("\u8BE5\u6587\u4EF6\u4E3A\u4E8C\u8FDB\u5236\u6587\u4EF6\u6216\u8D85\u8FC7 2 MB \u4E0A\u9650\uFF0C\u4E0D\u652F\u6301\u5728\u7EBF\u67E5\u770B\u7F16\u8F91\u3002", {
            type: "warning"
          });
          return;
        }
        J(e.relativePath);
      }
      function le(e) {
        if (!e) {
          $.value && J($.value, true);
          return;
        }
        J(e, true);
      }
      function se() {
        return __async(this, null, function* () {
          var _a;
          if (!(!u.service || !t.value)) {
            E.value = true, p.value = "", g.value = "";
            try {
              const e = yield ke(u.service.id, d.value);
              if (e.data.isValid) g.value = "JSON \u8BED\u6CD5\u6821\u9A8C\u901A\u8FC7\u3002";
              else {
                const a = e.data.lineNumber ? `\u7B2C ${e.data.lineNumber} \u884C\uFF0C\u7B2C ${(_a = e.data.bytePositionInLine) != null ? _a : 0} \u5B57\u8282` : "\u8BED\u6CD5\u9519\u8BEF";
                p.value = `JSON \u6821\u9A8C\u5931\u8D25\uFF08${a}\uFF09\uFF1A${e.data.errorMessage || "\u683C\u5F0F\u4E0D\u5408\u6CD5"}`;
              }
            } catch (e) {
              p.value = T(e, "JSON \u6821\u9A8C\u8BF7\u6C42\u5931\u8D25");
            } finally {
              E.value = false;
            }
          }
        });
      }
      function re() {
        p.value = "", g.value = "";
        try {
          const e = JSON.parse(d.value);
          d.value = JSON.stringify(e, null, 2), g.value = "\u5DF2\u683C\u5F0F\u5316 JSON\u3002";
        } catch (e) {
          p.value = `\u65E0\u6CD5\u683C\u5F0F\u5316\uFF08\u8BF7\u5148\u4FEE\u590D JSON \u8BED\u6CD5\u9519\u8BEF\uFF0C\u542B\u6CE8\u91CA\u7684 JSON \u8BF7\u624B\u52A8\u8C03\u6574\uFF09\uFF1A${(e == null ? void 0 : e.message) || ""}`;
        }
      }
      function W() {
        return __async(this, null, function* () {
          if (!(!u.service || !t.value || t.value.isReadOnly)) {
            O.value = true, p.value = "", g.value = "";
            try {
              const a = (yield he(u.service.id, {
                relativePath: t.value.relativePath,
                content: d.value
              })).data;
              if (N.value = d.value, g.value = a.backupRelativePath ? `\u914D\u7F6E\u5DF2\u4FDD\u5B58\u5E76\u751F\u6210\u5907\u4EFD\uFF1A${a.backupRelativePath}` : "\u914D\u7F6E\u5DF2\u4FDD\u5B58\u3002", yield Promise.all([
                B(w.value),
                ie(t.value.relativePath)
              ]), a.serviceIsRunning && a.suggestRestart) {
                const r = a.backupRelativePath ? `\u5E76\u751F\u6210\u5907\u4EFD ${a.backupRelativePath}` : "";
                try {
                  yield Y.confirm(`\u914D\u7F6E\u5DF2\u4FDD\u5B58${r}\uFF0C\u662F\u5426\u7ACB\u5373\u91CD\u542F\u670D\u52A1\u300C${u.service.serviceName}\u300D\u4F7F\u5176\u751F\u6548\uFF1F`, "\u914D\u7F6E\u5DF2\u4FDD\u5B58", {
                    confirmButtonText: "\u7ACB\u5373\u91CD\u542F",
                    cancelButtonText: "\u7A0D\u540E\u624B\u52A8\u91CD\u542F",
                    type: "success"
                  });
                  try {
                    const k = yield me(u.service.id);
                    K(k.data.message || "\u670D\u52A1\u91CD\u542F\u5B8C\u6210", {
                      type: k.data.isSuccess ? "success" : "error"
                    }), U("restarted", u.service.id);
                  } catch (e) {
                  }
                } catch (e) {
                }
              } else {
                const r = a.backupRelativePath ? `\uFF0C\u5DF2\u81EA\u52A8\u5907\u4EFD\u81F3 ${a.backupRelativePath}` : "";
                K(`\u914D\u7F6E\u5DF2\u4FDD\u5B58${r}`, {
                  type: "success"
                });
              }
            } catch (e) {
              p.value = T(e, "\u4FDD\u5B58\u914D\u7F6E\u6587\u4EF6\u5931\u8D25");
            } finally {
              O.value = false;
            }
          }
        });
      }
      function ie(e) {
        return __async(this, null, function* () {
          if (u.service) try {
            const a = yield ee(u.service.id, e);
            t.value = a.data, N.value = a.data.content, d.value = a.data.content;
          } catch (e2) {
          }
        });
      }
      function ne(e) {
        var _a;
        if (e.key === "Tab" && !((_a = t.value) == null ? void 0 : _a.isReadOnly)) {
          e.preventDefault();
          const a = e.target, r = a.selectionStart, k = a.selectionEnd;
          d.value = d.value.substring(0, r) + "  " + d.value.substring(k), requestAnimationFrame(() => {
            a.selectionStart = a.selectionEnd = r + 2;
          });
        } else (e.ctrlKey || e.metaKey) && e.key.toLowerCase() === "s" && (e.preventDefault(), !O.value && t.value && !t.value.isReadOnly && W());
      }
      return fe(() => {
        var _a;
        return [
          u.visible,
          (_a = u.service) == null ? void 0 : _a.id
        ];
      }, ([e, a]) => {
        e && a && (w.value = "", x.value = null, S.value = "", t.value = null, d.value = "", N.value = "", C.value = "", $.value = "", p.value = "", g.value = "", B(""));
      }), (e, a) => {
        var _a, _b;
        const r = P("el-button"), k = P("el-alert"), _ = P("el-tag"), oe = P("el-option"), ue = P("el-select"), ce = P("el-drawer"), G = pe("loading");
        return s(), n(ce, {
          modelValue: A.value,
          "onUpdate:modelValue": a[7] || (a[7] = (l) => A.value = l),
          title: `\u914D\u7F6E\u7BA1\u7406 \xB7 ${((_a = e.service) == null ? void 0 : _a.serviceName) || ""}${((_b = e.service) == null ? void 0 : _b.displayName) ? ` (${e.service.displayName})` : ""}`,
          size: "84%",
          "destroy-on-close": ""
        }, {
          default: o(() => {
            var _a2, _b2, _c;
            return [
              i("div", _e, [
                i("div", be, [
                  i("div", we, [
                    i("div", {
                      class: "text-xs font-medium truncate",
                      title: (_a2 = x.value) == null ? void 0 : _a2.workDirectory
                    }, " \u5DE5\u4F5C\u76EE\u5F55\u6587\u4EF6\u6811 ", 8, Ce),
                    z(r, {
                      size: "small",
                      link: "",
                      type: "primary",
                      icon: X(Z)("ep:refresh"),
                      loading: R.value,
                      onClick: a[0] || (a[0] = (l) => B(w.value))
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
                  i("div", $e, [
                    z(r, {
                      link: "",
                      type: "primary",
                      size: "small",
                      onClick: a[1] || (a[1] = (l) => B(""))
                    }, {
                      default: o(() => [
                        c(" \u6839\u76EE\u5F55 ")
                      ]),
                      _: 1
                    }),
                    (s(true), y(F, null, M(ae.value, (l) => (s(), y(F, {
                      key: l.path
                    }, [
                      Be,
                      z(r, {
                        link: "",
                        type: "primary",
                        size: "small",
                        onClick: (de) => B(l.path)
                      }, {
                        default: o(() => [
                          c(b(l.name), 1)
                        ]),
                        _: 2
                      }, 1032, [
                        "onClick"
                      ])
                    ], 64))), 128))
                  ]),
                  ((_b2 = x.value) == null ? void 0 : _b2.isTruncated) ? (s(), n(k, {
                    key: 0,
                    type: "warning",
                    "show-icon": "",
                    closable: false,
                    title: `\u5F53\u524D\u76EE\u5F55\u8D85\u8FC7 ${x.value.maxEntries} \u9879\uFF0C\u4EC5\u663E\u793A\u524D ${x.value.maxEntries} \u9879`
                  }, null, 8, [
                    "title"
                  ])) : f("", true),
                  q((s(), y("div", Pe, [
                    S.value ? (s(), n(k, {
                      key: 0,
                      type: "error",
                      "show-icon": "",
                      closable: false,
                      title: S.value
                    }, null, 8, [
                      "title"
                    ])) : x.value && x.value.items.length === 0 ? (s(), y("div", Se, " \u5F53\u524D\u76EE\u5F55\u4E3A\u7A7A ")) : (s(), y("div", Ne, [
                      (s(true), y(F, null, M(((_c = x.value) == null ? void 0 : _c.items) || [], (l) => {
                        var _a3;
                        return s(), y("div", {
                          key: l.relativePath,
                          class: L([
                            "flex items-center justify-between gap-2 px-2 py-1.5 rounded cursor-pointer text-xs transition-colors",
                            [
                              ((_a3 = t.value) == null ? void 0 : _a3.relativePath) === l.relativePath ? "bg-blue-50 dark:bg-blue-900/40 text-blue-600 font-medium" : "hover:bg-gray-100 dark:hover:bg-gray-800"
                            ]
                          ]),
                          onClick: (de) => te(l)
                        }, [
                          i("div", Fe, [
                            (s(), n(ye(X(Z)(l.isDirectory ? "ri:folder-3-line" : l.isBackupFile ? "ri:history-line" : "ri:file-code-line")), {
                              class: L([
                                "shrink-0 text-sm",
                                l.isDirectory ? "text-amber-500" : l.isBackupFile ? "text-orange-400" : "text-blue-500"
                              ])
                            }, null, 8, [
                              "class"
                            ])),
                            i("span", {
                              class: "truncate",
                              title: l.name
                            }, b(l.name), 9, Re)
                          ]),
                          i("div", Oe, [
                            l.isPreserved ? (s(), n(_, {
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
                            !l.isDirectory && H(l.name) ? (s(), n(_, {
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
                            l.isBackupFile ? (s(), n(_, {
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
                            l.isDirectory ? f("", true) : (s(), y("span", Je, b(Q(l.sizeBytes)), 1))
                          ])
                        ], 10, ze);
                      }), 128))
                    ]))
                  ])), [
                    [
                      G,
                      R.value
                    ]
                  ])
                ]),
                q((s(), y("div", De, [
                  t.value ? (s(), y(F, {
                    key: 1
                  }, [
                    i("div", Me, [
                      i("div", qe, [
                        i("span", Le, b(t.value.relativePath), 1),
                        t.value.isPreserved ? (s(), n(_, {
                          key: 0,
                          size: "small",
                          type: "success"
                        }, {
                          default: o(() => [
                            c(" \u5347\u7EA7\u4FDD\u7559 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        H(t.value.fileName) ? (s(), n(_, {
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
                        t.value.isBackupFile ? (s(), n(_, {
                          key: 2,
                          size: "small",
                          type: "warning"
                        }, {
                          default: o(() => [
                            c(" \u5907\u4EFD\u53EA\u8BFB\u9884\u89C8 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        I.value ? (s(), n(_, {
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
                        z(_, {
                          size: "small",
                          type: "info",
                          effect: "plain"
                        }, {
                          default: o(() => [
                            c(b(t.value.encoding), 1)
                          ]),
                          _: 1
                        }),
                        i("span", Ke, " \u4FEE\u6539\u4E8E " + b(t.value.lastModifiedTime), 1)
                      ]),
                      i("div", Ue, [
                        t.value.backups.length > 0 ? (s(), n(ue, {
                          key: 0,
                          modelValue: C.value,
                          "onUpdate:modelValue": a[2] || (a[2] = (l) => C.value = l),
                          size: "small",
                          clearable: "",
                          placeholder: "\u5386\u53F2 .bak \u5907\u4EFD\u9884\u89C8",
                          class: "!w-[230px]",
                          onChange: le
                        }, {
                          default: o(() => [
                            (s(true), y(F, null, M(t.value.backups, (l) => (s(), n(oe, {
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
                        t.value.isBackupFile && $.value ? (s(), n(r, {
                          key: 1,
                          size: "small",
                          onClick: a[3] || (a[3] = (l) => J($.value, true))
                        }, {
                          default: o(() => [
                            c(" \u8FD4\u56DE\u4E3B\u6587\u4EF6 ")
                          ]),
                          _: 1
                        })) : f("", true),
                        t.value.isJson && !t.value.isReadOnly ? (s(), n(r, {
                          key: 2,
                          size: "small",
                          onClick: re
                        }, {
                          default: o(() => [
                            c(" \u683C\u5F0F\u5316 JSON ")
                          ]),
                          _: 1
                        })) : f("", true),
                        t.value.isJson ? (s(), n(r, {
                          key: 3,
                          size: "small",
                          loading: E.value,
                          onClick: se
                        }, {
                          default: o(() => [
                            c(" \u6821\u9A8C JSON ")
                          ]),
                          _: 1
                        }, 8, [
                          "loading"
                        ])) : f("", true),
                        z(r, {
                          type: "primary",
                          size: "small",
                          loading: O.value,
                          disabled: t.value.isReadOnly,
                          onClick: W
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
                    p.value ? (s(), n(k, {
                      key: 0,
                      type: "error",
                      "show-icon": "",
                      title: p.value,
                      onClose: a[4] || (a[4] = (l) => p.value = "")
                    }, null, 8, [
                      "title"
                    ])) : g.value ? (s(), n(k, {
                      key: 1,
                      type: "success",
                      "show-icon": "",
                      title: g.value,
                      onClose: a[5] || (a[5] = (l) => g.value = "")
                    }, null, 8, [
                      "title"
                    ])) : f("", true),
                    q(i("textarea", {
                      "onUpdate:modelValue": a[6] || (a[6] = (l) => d.value = l),
                      readonly: t.value.isReadOnly,
                      spellcheck: "false",
                      class: L([
                        "flex-1 w-full resize-none border-0 outline-none p-3 font-mono text-xs leading-5 bg-[#1e1e1e] text-[#d4d4d4]",
                        {
                          "opacity-85 cursor-default": t.value.isReadOnly
                        }
                      ]),
                      onKeydown: ne
                    }, null, 42, Ae), [
                      [
                        ge,
                        d.value
                      ]
                    ]),
                    i("div", Ie, [
                      i("span", null, [
                        c("SHA256: "),
                        i("code", He, b(t.value.sha256.slice(0, 16)) + "...", 1)
                      ]),
                      i("span", null, "\u5927\u5C0F\uFF1A" + b(Q(t.value.sizeBytes)) + " \xB7 Ctrl+S \u5FEB\u901F\u4FDD\u5B58", 1)
                    ])
                  ], 64)) : (s(), y("div", Ve, je))
                ])), [
                  [
                    G,
                    V.value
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
