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
import { d as J, v as b, q as x, J as Q, r as _, j as G, o, h as c, i as r, f as s, g as p, U as i, V as u, b as V, w as H, c as v, Q as B, R as $, S as D, aP as K, aA as O, _ as W, __tla as __tla_0 } from "./index-D2_i-WLu.js";
import { d as X, r as Y, __tla as __tla_1 } from "./config-B_kxlO6J.js";
let Re;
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
  let Z, ee, te, ae, se, le, ie, oe, ne, de, re, ce, ue, fe, pe, ve, ge, he, me, _e, ye, be;
  Z = {
    class: "flex flex-col gap-3"
  };
  ee = {
    class: "flex flex-wrap items-center justify-between gap-2"
  };
  te = {
    class: "flex flex-wrap items-center gap-2 text-xs"
  };
  ae = {
    class: "flex flex-wrap items-center gap-2"
  };
  se = {
    class: "diff-viewport border border-gray-200 dark:border-gray-700 rounded overflow-auto bg-[#1e1e1e] text-[#d4d4d4] font-mono text-xs"
  };
  le = {
    key: 0,
    class: "min-w-[820px]"
  };
  ie = {
    class: "grid grid-cols-2 sticky top-0 z-10 bg-[#252526] border-b border-[#3c3c3c] text-[11px] font-sans"
  };
  oe = {
    class: "px-3 py-1.5 border-r border-[#3c3c3c] truncate text-gray-300"
  };
  ne = {
    class: "px-3 py-1.5 truncate text-gray-300"
  };
  de = {
    class: "diff-gutter"
  };
  re = {
    class: "diff-sign"
  };
  ce = {
    class: "diff-code"
  };
  ue = {
    class: "diff-gutter"
  };
  fe = {
    class: "diff-sign"
  };
  pe = {
    class: "diff-code"
  };
  ve = {
    key: 1,
    class: "min-w-[640px]"
  };
  ge = {
    class: "px-3 py-1.5 sticky top-0 z-10 bg-[#252526] border-b border-[#3c3c3c] text-[11px] font-sans text-gray-300 flex items-center justify-between"
  };
  he = {
    class: "diff-gutter"
  };
  me = {
    class: "diff-gutter border-r border-[#3c3c3c]"
  };
  _e = {
    class: "diff-sign"
  };
  ye = {
    class: "diff-code"
  };
  be = J({
    __name: "ConfigDiffDialog",
    props: {
      visible: {
        type: Boolean
      },
      serviceId: {},
      serviceName: {},
      mode: {},
      leftRelativePath: {},
      rightRelativePath: {},
      targetRelativePath: {},
      backupRelativePath: {}
    },
    emits: [
      "update:visible",
      "apply-draft",
      "restored"
    ],
    setup(I, { emit: U }) {
      const e = I, P = U, k = b({
        get: () => e.visible,
        set: (t) => P("update:visible", t)
      }), T = x("side-by-side"), N = x(false), C = x(false), R = x(""), l = x(null), z = b(() => e.mode === "new" ? `\u5F53\u524D\u73B0\u7F51\u914D\u7F6E \xB7 ${e.leftRelativePath}` : `\u5386\u53F2\u5907\u4EFD \xB7 ${e.leftRelativePath}`), E = b(() => e.mode === "new" ? `\u65B0\u7248\u53C2\u8003\u914D\u7F6E (.new) \xB7 ${e.rightRelativePath}` : `\u5F53\u524D\u73B0\u7F51\u914D\u7F6E \xB7 ${e.rightRelativePath}`), M = b(() => e.mode === "new" ? `\u914D\u7F6E\u5BF9\u6BD4 (.new \u65B0\u7248\u53C2\u8003) \xB7 ${e.serviceName}` : `\u914D\u7F6E\u5BF9\u6BD4 (.bak \u5386\u53F2\u5907\u4EFD) \xB7 ${e.serviceName}`), j = b(() => {
        var _a, _b, _c, _d, _e2;
        const t = ((_a = l.value) == null ? void 0 : _a.lines) || [], d = [];
        let n = 0;
        for (; n < t.length; ) {
          const f = t[n];
          if (f.type === "Unchanged") {
            d.push({
              leftLineNumber: (_b = f.leftLineNumber) != null ? _b : null,
              leftText: f.text,
              leftType: "Unchanged",
              rightLineNumber: (_c = f.rightLineNumber) != null ? _c : null,
              rightText: f.text,
              rightType: "Unchanged"
            }), n++;
            continue;
          }
          const y = [], g = [];
          for (; n < t.length && t[n].type !== "Unchanged"; ) t[n].type === "Removed" ? y.push(t[n]) : t[n].type === "Added" && g.push(t[n]), n++;
          const w = Math.max(y.length, g.length);
          for (let h = 0; h < w; h++) {
            const m = y[h], a = g[h];
            d.push({
              leftLineNumber: (_d = m == null ? void 0 : m.leftLineNumber) != null ? _d : null,
              leftText: m ? m.text : "",
              leftType: m ? "Removed" : "Empty",
              rightLineNumber: (_e2 = a == null ? void 0 : a.rightLineNumber) != null ? _e2 : null,
              rightText: a ? a.text : "",
              rightType: a ? "Added" : "Empty"
            });
          }
        }
        return d;
      });
      function A(t, d) {
        var _a, _b, _c, _d, _e2;
        return ((_c = (_b = (_a = t == null ? void 0 : t.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e2 = (_d = t == null ? void 0 : t.response) == null ? void 0 : _d.data) == null ? void 0 : _e2.message) || (t == null ? void 0 : t.message) || d;
      }
      function F() {
        return __async(this, null, function* () {
          if (!(!e.serviceId || !e.leftRelativePath || !e.rightRelativePath)) {
            N.value = true, R.value = "", l.value = null;
            try {
              const t = yield X(e.serviceId, e.leftRelativePath, e.rightRelativePath);
              l.value = t.data;
            } catch (t) {
              R.value = A(t, "\u52A0\u8F7D\u914D\u7F6E\u5DEE\u5F02\u5BF9\u6BD4\u5931\u8D25");
            } finally {
              N.value = false;
            }
          }
        });
      }
      function S() {
        l.value && (P("apply-draft", l.value.rightContent), k.value = false);
      }
      function q() {
        return __async(this, null, function* () {
          const t = e.backupRelativePath || e.leftRelativePath;
          if (!(!e.serviceId || !e.targetRelativePath || !t)) {
            try {
              yield K.confirm(`\u786E\u5B9A\u5C06\u300C${e.targetRelativePath}\u300D\u4E00\u952E\u8FD8\u539F\u4E3A\u5907\u4EFD\u300C${t}\u300D\u5417\uFF1F\u8FD8\u539F\u524D\u7CFB\u7EDF\u4F1A\u81EA\u52A8\u4E3A\u5F53\u524D\u73B0\u7F51\u914D\u7F6E\u751F\u6210\u65B0\u7684\u65F6\u95F4\u6233 .bak \u5907\u4EFD\u3002`, "\u786E\u8BA4\u4E00\u952E\u8FD8\u539F\u5907\u4EFD", {
                confirmButtonText: "\u786E\u8BA4\u8FD8\u539F",
                cancelButtonText: "\u53D6\u6D88",
                type: "warning"
              });
            } catch (e2) {
              return;
            }
            C.value = true;
            try {
              const d = yield Y(e.serviceId, {
                targetRelativePath: e.targetRelativePath,
                backupRelativePath: t
              });
              P("restored", d.data), k.value = false;
            } catch (d) {
              O(A(d, "\u8FD8\u539F\u5386\u53F2\u5907\u4EFD\u5931\u8D25"), {
                type: "error"
              });
            } finally {
              C.value = false;
            }
          }
        });
      }
      return Q(() => [
        e.visible,
        e.serviceId,
        e.leftRelativePath,
        e.rightRelativePath
      ], ([t]) => {
        t && F();
      }), (t, d) => {
        const n = _("el-tag"), f = _("el-radio-button"), y = _("el-radio-group"), g = _("el-button"), w = _("el-alert"), h = _("el-dialog"), m = G("loading");
        return o(), c(h, {
          modelValue: k.value,
          "onUpdate:modelValue": d[1] || (d[1] = (a) => k.value = a),
          title: M.value,
          width: "88%",
          top: "4vh",
          "destroy-on-close": "",
          "append-to-body": ""
        }, {
          default: r(() => {
            var _a;
            return [
              s("div", Z, [
                s("div", ee, [
                  s("div", te, [
                    l.value ? (o(), c(n, {
                      key: 0,
                      type: "success",
                      size: "small"
                    }, {
                      default: r(() => [
                        p(" +" + i(l.value.addedLineCount) + " \u65B0\u589E ", 1)
                      ]),
                      _: 1
                    })) : u("", true),
                    l.value ? (o(), c(n, {
                      key: 1,
                      type: "danger",
                      size: "small"
                    }, {
                      default: r(() => [
                        p(" -" + i(l.value.removedLineCount) + " \u5220\u9664 ", 1)
                      ]),
                      _: 1
                    })) : u("", true),
                    l.value && l.value.addedLineCount === 0 && l.value.removedLineCount === 0 ? (o(), c(n, {
                      key: 2,
                      type: "info",
                      size: "small"
                    }, {
                      default: r(() => [
                        p(" \u5185\u5BB9\u5B8C\u5168\u4E00\u81F4 ")
                      ]),
                      _: 1
                    })) : u("", true),
                    l.value ? (o(), c(n, {
                      key: 3,
                      type: "info",
                      effect: "plain",
                      size: "small"
                    }, {
                      default: r(() => [
                        p(" \u7F16\u7801\uFF1A" + i(l.value.leftEncoding) + " / " + i(l.value.rightEncoding), 1)
                      ]),
                      _: 1
                    })) : u("", true)
                  ]),
                  s("div", ae, [
                    V(y, {
                      modelValue: T.value,
                      "onUpdate:modelValue": d[0] || (d[0] = (a) => T.value = a),
                      size: "small"
                    }, {
                      default: r(() => [
                        V(f, {
                          value: "side-by-side"
                        }, {
                          default: r(() => [
                            p("\u5DE6\u53F3\u5E76\u6392\u5BF9\u6BD4")
                          ]),
                          _: 1
                        }),
                        V(f, {
                          value: "unified"
                        }, {
                          default: r(() => [
                            p("\u884C\u5185\u5BF9\u6BD4")
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "modelValue"
                    ]),
                    t.mode === "new" && l.value ? (o(), c(g, {
                      key: 0,
                      type: "primary",
                      size: "small",
                      onClick: S
                    }, {
                      default: r(() => [
                        p(" \u8F7D\u5165\u65B0\u7248\u5185\u5BB9\u5230\u7F16\u8F91\u5668 ")
                      ]),
                      _: 1
                    })) : u("", true),
                    t.mode === "backup" && l.value ? (o(), c(g, {
                      key: 1,
                      type: "warning",
                      size: "small",
                      loading: C.value,
                      onClick: q
                    }, {
                      default: r(() => [
                        p(" \u4E00\u952E\u8FD8\u539F\u6B64\u5907\u4EFD ")
                      ]),
                      _: 1
                    }, 8, [
                      "loading"
                    ])) : u("", true)
                  ])
                ]),
                ((_a = l.value) == null ? void 0 : _a.isFallbackDiff) ? (o(), c(w, {
                  key: 0,
                  type: "info",
                  "show-icon": "",
                  closable: false,
                  title: "\u6587\u4EF6\u884C\u6570\u8F83\u5927\uFF0C\u5DF2\u81EA\u52A8\u5207\u6362\u4E3A\u8F7B\u91CF\u7EBF\u6027\u9010\u884C\u5BF9\u6BD4\u4EE5\u4FDD\u8BC1\u54CD\u5E94\u6027\u80FD\u3002"
                })) : u("", true),
                R.value ? (o(), c(w, {
                  key: 1,
                  type: "error",
                  "show-icon": "",
                  closable: false,
                  title: R.value
                }, null, 8, [
                  "title"
                ])) : u("", true),
                H((o(), v("div", se, [
                  l.value ? (o(), v(B, {
                    key: 0
                  }, [
                    T.value === "side-by-side" ? (o(), v("div", le, [
                      s("div", ie, [
                        s("div", oe, i(z.value), 1),
                        s("div", ne, i(E.value), 1)
                      ]),
                      (o(true), v(B, null, $(j.value, (a, L) => {
                        var _a2, _b;
                        return o(), v("div", {
                          key: L,
                          class: "grid grid-cols-2 border-b border-[#2a2a2a] leading-5"
                        }, [
                          s("div", {
                            class: D([
                              "flex border-r border-[#3c3c3c] min-w-0",
                              {
                                "diff-line-removed": a.leftType === "Removed",
                                "diff-line-empty": a.leftType === "Empty"
                              }
                            ])
                          }, [
                            s("span", de, i((_a2 = a.leftLineNumber) != null ? _a2 : ""), 1),
                            s("span", re, i(a.leftType === "Removed" ? "-" : ""), 1),
                            s("span", ce, i(a.leftText), 1)
                          ], 2),
                          s("div", {
                            class: D([
                              "flex min-w-0",
                              {
                                "diff-line-added": a.rightType === "Added",
                                "diff-line-empty": a.rightType === "Empty"
                              }
                            ])
                          }, [
                            s("span", ue, i((_b = a.rightLineNumber) != null ? _b : ""), 1),
                            s("span", fe, i(a.rightType === "Added" ? "+" : ""), 1),
                            s("span", pe, i(a.rightText), 1)
                          ], 2)
                        ]);
                      }), 128))
                    ])) : (o(), v("div", ve, [
                      s("div", ge, [
                        s("span", null, i(z.value) + " \u2192 " + i(E.value), 1)
                      ]),
                      (o(true), v(B, null, $(l.value.lines, (a, L) => {
                        var _a2, _b;
                        return o(), v("div", {
                          key: L,
                          class: D([
                            "flex border-b border-[#2a2a2a] leading-5",
                            {
                              "diff-line-added": a.type === "Added",
                              "diff-line-removed": a.type === "Removed"
                            }
                          ])
                        }, [
                          s("span", he, i((_a2 = a.leftLineNumber) != null ? _a2 : ""), 1),
                          s("span", me, i((_b = a.rightLineNumber) != null ? _b : ""), 1),
                          s("span", _e, i(a.type === "Added" ? "+" : a.type === "Removed" ? "-" : " "), 1),
                          s("span", ye, i(a.text), 1)
                        ], 2);
                      }), 128))
                    ]))
                  ], 64)) : u("", true)
                ])), [
                  [
                    m,
                    N.value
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
  Re = W(be, [
    [
      "__scopeId",
      "data-v-76b371aa"
    ]
  ]);
}));
export {
  __tla,
  Re as default
};
